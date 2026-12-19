using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ValheimEnforcer.modules.notifications {

    internal enum PostOutcome {
        Sent,
        /// <summary>Discord asked for a pause. Worth sending again.</summary>
        RateLimited,
        /// <summary>Discord or the proxy did not answer properly. Worth sending again.</summary>
        Unreachable,
        /// <summary>Discord will not take this message, however often it is sent.</summary>
        Rejected,
        /// <summary>The webhook was deleted or its URL is wrong. Discord throttles servers that keep posting to one.</summary>
        WebhookGone,
    }

    internal readonly struct PostResult {
        internal readonly PostOutcome Outcome;
        /// <summary>What went wrong, for the log. Null for a post that was sent.</summary>
        internal readonly string Problem;
        /// <summary>Seconds Discord asked to wait before the next post.</summary>
        internal readonly double Wait;

        internal PostResult(PostOutcome outcome, string problem = null, double wait = 0) {
            Outcome = outcome;
            Problem = problem;
            Wait = wait;
        }
    }

    /// <summary>
    /// Gathers chat lines into as few posts as Discord's limits on a webhook need, and keeps them while Discord
    /// cannot be reached. Main thread only; the post it starts runs elsewhere and is picked up by a later
    /// <see cref="Update"/>.
    /// </summary>
    internal sealed class ChatRelayQueue {

        internal const int MaxLines = 500;
        /// <summary>Discord refuses a message over 2000 characters; the rest is room for a template's own text.</summary>
        internal const int MaxBatchLength = 1800;
        // Discord publishes no number for webhooks. In practice one takes about 30 posts a minute.
        private const double SecondsBetweenPosts = 2;
        private const double FirstRetrySeconds = 5;
        // Older versions of Discord's API, which a webhook URL without a version may get, give Retry-After in
        // milliseconds. Read as seconds that would stop the chat for hours.
        private const double LongestWaitSeconds = 60;

        private readonly Func<string, Task<PostResult>> post;
        private readonly Func<double> clock;
        private readonly Queue<string> lines = new Queue<string>();

        private string batch;
        private Task<PostResult> sending;
        private double nextPostAt;
        private int skipped;
        private int failures;

        /// <param name="post">Posts the lines of one message. Must report failures rather than throw.</param>
        /// <param name="clock">Seconds, from any starting point.</param>
        internal ChatRelayQueue(Func<string, Task<PostResult>> post, Func<double> clock) {
            this.post = post;
            this.clock = clock;
        }

        /// <summary>True once Discord says the webhook does not exist. Nothing is posted until <see cref="Reopen"/>.</summary>
        internal bool WebhookGone { get; private set; }

        private bool HasWork { get { return sending != null || batch != null || lines.Count > 0; } }

        /// <summary>For a changed webhook URL: forgets what went wrong with the old one, not the lines waiting.</summary>
        internal void Reopen() {
            WebhookGone = false;
            failures = 0;
            nextPostAt = 0;
        }

        internal void Add(string line) {
            if (WebhookGone) { return; }
            lines.Enqueue(line);
            if (lines.Count > MaxLines) {
                lines.Dequeue();
                skipped++;
            }
        }

        internal void Update() {
            if (sending != null) {
                if (!sending.IsCompleted) { return; }
                PostResult result = sending.Result;
                sending = null;
                Settle(result);
            }
            if (!HasWork || clock() < nextPostAt) { return; }
            if (batch == null) { batch = NextBatch(); }
            sending = post(batch);
        }

        /// <summary>Posts what is waiting, blocking for at most <paramref name="seconds"/>.</summary>
        internal void Flush(double seconds) {
            double end = clock() + seconds;
            while (HasWork && clock() < end && (sending != null || nextPostAt < end)) {
                Update();
                Thread.Sleep(10);
            }
        }

        private void Settle(PostResult result) {
            double wait = SecondsBetweenPosts;
            switch (result.Outcome) {
                case PostOutcome.Sent:
                    if (failures > 0) { Logger.LogInfo("Chat relay: posting to Discord again."); }
                    failures = 0;
                    batch = null;
                    wait = result.Wait;
                    break;
                case PostOutcome.RateLimited:
                    wait = result.Wait;
                    break;
                case PostOutcome.Unreachable:
                    LogFirst($"{result.Problem} Trying again until it works.");
                    wait = FirstRetrySeconds * Math.Pow(2, Math.Min(failures, 5) - 1);
                    break;
                case PostOutcome.Rejected:
                    LogFirst($"{result.Problem} Those lines are lost.");
                    batch = null;
                    break;
                case PostOutcome.WebhookGone:
                    Logger.LogWarning($"Chat relay: {result.Problem} No chat is posted until WebhookUrlChat changes or the server restarts.");
                    WebhookGone = true;
                    batch = null;
                    lines.Clear();
                    skipped = 0;
                    break;
            }
            nextPostAt = clock() + Math.Min(LongestWaitSeconds, Math.Max(SecondsBetweenPosts, wait));
        }

        // Once until a post gets through: a busy chat would otherwise repeat it every few seconds.
        private void LogFirst(string problem) {
            if (failures++ == 0) { Logger.LogWarning($"Chat relay: {problem}"); }
        }

        private string NextBatch() {
            StringBuilder text = new StringBuilder();
            if (skipped > 0) {
                text.Append($"*{skipped} earlier messages were skipped.*");
                skipped = 0;
            }
            while (lines.Count > 0 && (text.Length == 0 || text.Length + 1 + lines.Peek().Length <= MaxBatchLength)) {
                if (text.Length > 0) { text.Append('\n'); }
                text.Append(lines.Dequeue());
            }
            return text.ToString();
        }
    }
}
