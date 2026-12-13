using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;

namespace ValheimEnforcer.modules.mods {

    /// <summary>Why a request came back with nothing.</summary>
    internal sealed class FetchError {
        internal readonly string Reason;
        /// <summary>The site answered that there is no such thing, as opposed to not answering properly.</summary>
        internal readonly bool Missing;
        /// <summary>The site never answered. Worth not asking it again for a while: each try costs the full timeout.</summary>
        internal readonly bool TimedOut;

        internal FetchError(string reason, bool missing = false, bool timedOut = false) {
            Reason = reason;
            Missing = missing;
            TimedOut = timedOut;
        }

        public override string ToString() { return Reason; }
    }

    /// <summary>
    /// The one way this mod reaches the network for a mod archive: a <see cref="PackageSite"/>'s own hosts,
    /// nothing else.
    ///
    /// Compiled into the mod sync add-on as well, so the server's hash resolver and the player's installer are
    /// held to the same allowlist, the same per-hop redirect check and the same byte cap. Keeping a second copy
    /// for the client would be the copy that drifts, and the client is the side that writes what it downloads to
    /// disk.
    /// </summary>
    internal static class PackageHttp {

        private const string HexiumApi = "https://valheim.hexium.gg/api/";
        private const long MaxJsonBytes = 4L * 1024 * 1024;
        private const int MaxRedirects = 5;

        // AllowAutoRedirect is off so every hop can be re-checked against the allowlist; following redirects
        // automatically would let a redirect walk the request off it. thunderstore.io/package/download/...
        // always 302s to the CDN, so this path runs on every fetch from there.
        private static readonly HttpClient http = new HttpClient(
            new HttpClientHandler { AllowAutoRedirect = false, AutomaticDecompression = DecompressionMethods.None }) {
            Timeout = TimeSpan.FromSeconds(90)
        };

        /// <summary>Whether an address belongs to the site being asked. One site's redirect never reaches another.</summary>
        internal static bool IsAllowedUrl(PackageSite site, string url) {
            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out Uri u)) { return false; }
            if (site.Host != null) {
                return string.Equals(u.GetLeftPart(UriPartial.Authority), site.BaseUrl, StringComparison.OrdinalIgnoreCase);
            }
            if (u.Scheme != "https" || !u.IsDefaultPort) { return false; }
            // The domain and anything under it, rather than a list of hosts: Thunderstore has renamed its CDN
            // host before, and a fixed list then refused every download.
            string domain = site.Equals(PackageSite.Hexium) ? "hexium.gg" : "thunderstore.io";
            return string.Equals(u.Host, domain, StringComparison.OrdinalIgnoreCase)
                || u.Host.EndsWith("." + domain, StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>
        /// Downloads the archive of one exact package version into memory. Null with <paramref name="error"/>
        /// saying why; the caller decides what a failure means for it (the resolver backs off, the client sync
        /// stops and tells the player).
        /// </summary>
        internal static MemoryStream Download(PackageSpec spec, long capBytes, CancellationToken token, out FetchError error) {
            string path = $"{spec.Owner}/{spec.Name}/{spec.Version}";
            string url;
            if (spec.Site.Host != null) {
                url = $"{StrataPackages(spec.Site)}/{path}/download";
            } else if (spec.Site.Equals(PackageSite.Hexium)) {
                // Hexium files its archives under a number only its API gives out.
                JObject version = FetchJson(spec.Site, $"{HexiumApi}experimental/package/{path}/", token, out error);
                if (version == null) { return null; }
                url = version["download_url"]?.ToString();
            } else {
                url = $"https://thunderstore.io/package/download/{path}/";
            }
            return Fetch(spec.Site, url, capBytes, token, out error);
        }

        /// <summary>The address under which a Strata host lists its Valheim packages.</summary>
        internal static string StrataPackages(PackageSite site) { return site.BaseUrl + "/api/v2/communities/valheim/packages"; }

        /// <summary>The address of the Hexium package that declares a plugin id.</summary>
        internal static string HexiumPackageOf(string pluginId) { return HexiumApi + "v1/package/guid/" + Uri.EscapeDataString(pluginId) + "/"; }

        internal static JObject FetchJson(PackageSite site, string url, CancellationToken token, out FetchError error) {
            using (MemoryStream body = Fetch(site, url, MaxJsonBytes, token, out error)) {
                if (body == null) { return null; }
                try {
                    return JObject.Parse(Encoding.UTF8.GetString(body.ToArray()));
                } catch (JsonException e) {
                    error = new FetchError($"the answer could not be read ({e.Message})");
                    return null;
                }
            }
        }

        /// <summary>
        /// Downloads to memory with a hard byte cap, following redirects manually so each hop is re-validated.
        /// Content-Length is checked when present but never trusted - the cap is enforced while streaming too,
        /// so an absent or lying header cannot make this allocate without bound.
        /// </summary>
        private static MemoryStream Fetch(PackageSite site, string url, long capBytes, CancellationToken token, out FetchError error) {
            try {
                return FetchUnguarded(site, url, capBytes, token, out error);
            } catch (OperationCanceledException) when (!token.IsCancellationRequested) {
                // HttpClient reports its own timeout as a cancellation.
                error = new FetchError("it did not answer in time", timedOut: true);
            } catch (Exception e) when (e is HttpRequestException || e is WebException || e is IOException) {
                // Mono's socket messages end in a line break and NULs.
                error = new FetchError(e.GetBaseException().Message.Trim('\0', '\r', '\n', ' '));
            }
            return null;
        }

        private static MemoryStream FetchUnguarded(PackageSite site, string url, long capBytes, CancellationToken token, out FetchError error) {
            error = null;
            string current = url;

            for (int hop = 0; hop <= MaxRedirects; hop++) {
                if (!IsAllowedUrl(site, current)) {
                    error = new FetchError($"refused to follow '{current}': not an address of {site.Label}");
                    return null;
                }

                using (HttpResponseMessage response = http.GetAsync(current, HttpCompletionOption.ResponseHeadersRead, token).GetAwaiter().GetResult()) {
                    if ((int)response.StatusCode >= 300 && (int)response.StatusCode < 400) {
                        Uri location = response.Headers.Location;
                        if (location == null) {
                            error = new FetchError($"HTTP {(int)response.StatusCode} with no redirect target");
                            return null;
                        }
                        current = location.IsAbsoluteUri ? location.ToString() : new Uri(new Uri(current), location).ToString();
                        continue;
                    }

                    if (!response.IsSuccessStatusCode) {
                        error = new FetchError($"HTTP {(int)response.StatusCode}", missing: response.StatusCode == HttpStatusCode.NotFound);
                        return null;
                    }

                    long? declared = response.Content.Headers.ContentLength;
                    if (declared.HasValue && declared.Value > capBytes) {
                        error = new FetchError($"it is {declared.Value / (1024 * 1024)}MB, over the {capBytes / (1024 * 1024)}MB limit");
                        return null;
                    }

                    MemoryStream buffer = new MemoryStream(declared.HasValue ? (int)Math.Min(declared.Value, capBytes) : 1 << 20);
                    try {
                        using (Stream body = response.Content.ReadAsStreamAsync().GetAwaiter().GetResult()) {
                            byte[] chunk = new byte[64 * 1024];
                            long total = 0;
                            int read;
                            while ((read = body.Read(chunk, 0, chunk.Length)) > 0) {
                                token.ThrowIfCancellationRequested();
                                total += read;
                                if (total > capBytes) {
                                    error = new FetchError($"it passed the {capBytes / (1024 * 1024)}MB limit while downloading");
                                    buffer.Dispose();
                                    return null;
                                }
                                buffer.Write(chunk, 0, read);
                            }
                        }
                        buffer.Position = 0;
                        return buffer;
                    } catch {
                        buffer.Dispose();
                        throw;
                    }
                }
            }

            error = new FetchError($"more than {MaxRedirects} redirects");
            return null;
        }
    }
}
