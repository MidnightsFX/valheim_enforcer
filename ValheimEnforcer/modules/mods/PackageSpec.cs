using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace ValheimEnforcer.modules.mods {

    /// <summary>
    /// A site mod packages are downloaded from: Thunderstore, Hexium, or one Strata mod host. Anyone can run a
    /// Strata host, so each address is a site of its own.
    /// </summary>
    internal sealed class PackageSite : IEquatable<PackageSite> {

        internal const string ThunderstoreKind = "Thunderstore";
        internal const string HexiumKind = "Hexium";
        internal const string StrataKind = "Strata";

        private const string HexiumPrefix = "hexium/";

        internal static readonly PackageSite Thunderstore = new PackageSite(ThunderstoreKind, null);
        internal static readonly PackageSite Hexium = new PackageSite(HexiumKind, null);

        // Requires a dot, so a mistyped site name ("thunderstore/Owner-Mod") is reported as unreadable instead
        // of being taken for a host.
        private static readonly Regex HostPart = new Regex(
            @"^(localhost|[a-z0-9]([a-z0-9-]*[a-z0-9])?(\.[a-z0-9]([a-z0-9-]*[a-z0-9])?)+)(:[0-9]{1,5})?$", RegexOptions.Compiled);

        /// <summary>Which kind of site this is, as hashSource and packageSource record it.</summary>
        internal readonly string Kind;

        /// <summary>"host" or "host:port" of a Strata host; null for the other two.</summary>
        internal readonly string Host;

        private PackageSite(string kind, string host) {
            Kind = kind;
            Host = host;
        }

        /// <summary>What to call it in logs and to players.</summary>
        internal string Label { get { return Host ?? Kind; } }

        /// <summary>What goes in front of "Owner-Name-Version" in Mods.yaml. Nothing for Thunderstore.</summary>
        internal string Prefix {
            get { return Host != null ? Host + "/" : Kind == HexiumKind ? HexiumPrefix : ""; }
        }

        /// <summary>A Strata host's address. https always, except on this machine - the rule Strata itself uses.</summary>
        internal string BaseUrl { get { return Scheme(Host) + "://" + Host; } }

        private static string Scheme(string host) {
            string name = host.Split(':')[0];
            return name == "localhost" || name == "127.0.0.1" ? "http" : "https";
        }

        /// <summary>
        /// Reads a Strata host as an admin or player types it: "mods.example.com", with a port if it has one, or
        /// the address copied from a browser. A path, or http:// to another machine, is refused.
        /// </summary>
        internal static bool TryParseHost(string text, out PackageSite site) {
            site = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 300) { return false; }
            string host = text.Trim().ToLowerInvariant();
            bool plain = host.StartsWith("http://", StringComparison.Ordinal);
            if (plain) { host = host.Substring(7); }
            if (host.StartsWith("https://", StringComparison.Ordinal)) { host = host.Substring(8); }
            host = host.TrimEnd('/');
            if (!HostPart.IsMatch(host)) { return false; }
            if (plain && Scheme(host) != "http") { return false; }
            if (!Uri.TryCreate(Scheme(host) + "://" + host, UriKind.Absolute, out Uri uri)) { return false; }
            // Authority drops a port that is the default anyway, so both spellings are the same site.
            site = new PackageSite(StrataKind, uri.Authority);
            return true;
        }

        /// <summary>The Strata hosts in a comma separated setting, in order, without repeats.</summary>
        internal static List<PackageSite> ParseHosts(string list, out List<string> unreadable) {
            List<PackageSite> hosts = new List<PackageSite>();
            unreadable = new List<string>();
            foreach (string item in (list ?? "").Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)) {
                if (string.IsNullOrWhiteSpace(item)) { continue; }
                if (!TryParseHost(item, out PackageSite host)) { unreadable.Add(item.Trim()); continue; }
                if (!hosts.Contains(host)) { hosts.Add(host); }
            }
            return hosts;
        }

        /// <summary>Whether a hashSource or packageSource value names a site, rather than Local, Manual or Manifest.</summary>
        internal static bool IsKind(string source) {
            return new[] { ThunderstoreKind, HexiumKind, StrataKind }.Contains(source, StringComparer.OrdinalIgnoreCase);
        }

        /// <summary>Splits the site off the front of a Mods.yaml package.</summary>
        internal static bool TrySplit(string text, out PackageSite site, out string coordinates) {
            site = Thunderstore;
            coordinates = text;
            int slash = text.IndexOf('/');
            if (slash < 0) { return true; }
            coordinates = text.Substring(slash + 1);
            if (string.Equals(text.Substring(0, slash + 1), HexiumPrefix, StringComparison.OrdinalIgnoreCase)) {
                site = Hexium;
                return true;
            }
            return TryParseHost(text.Substring(0, slash), out site);
        }

        public bool Equals(PackageSite other) { return other != null && Kind == other.Kind && Host == other.Host; }
        public override bool Equals(object obj) { return Equals(obj as PackageSite); }
        public override int GetHashCode() { return Label.GetHashCode(); }
        public override string ToString() { return Label; }
    }

    /// <summary>
    /// One package, as Mods.yaml names it: "Owner-Name-Version" on Thunderstore, with "hexium/" or a Strata host
    /// and "/" in front for the others. The version may be left out.
    ///
    /// The patterns are also the injection guard for the request addresses built from these parts: no '/', '%'
    /// or ".." survives them, so nothing typed in Mods.yaml or sent by a server can change what is asked for.
    /// </summary>
    internal sealed class PackageSpec {

        private const string NumberedVersion = @"[0-9]{1,6}\.[0-9]{1,6}\.[0-9]{1,6}";

        // Owner and package names cannot contain '-', so splitting on it is unambiguous.
        private static readonly Regex Coordinate = new Regex(
            @"^(?<owner>[A-Za-z0-9_]+)-(?<name>[A-Za-z0-9_]+)(?:-(?<version>" + NumberedVersion + @"))?$", RegexOptions.Compiled);

        // Hexium allows '-' in an owner's name (not in a package's), and pre-release versions like 1.2.0-beta.3.
        private static readonly Regex HexiumCoordinate = new Regex(
            @"^(?<owner>[A-Za-z0-9_]+(?:-[A-Za-z0-9_]+)*)-(?<name>[A-Za-z0-9_]+)(?:-(?<version>" + NumberedVersion + @"(?:-[A-Za-z0-9]+(?:\.[A-Za-z0-9]+)*)?))?$", RegexOptions.Compiled);

        private static readonly Regex VersionPart = new Regex("^" + NumberedVersion + "$", RegexOptions.Compiled);

        internal readonly PackageSite Site;
        internal readonly string Owner;
        internal readonly string Name;
        /// <summary>Null when the package was named without one.</summary>
        internal readonly string Version;

        private PackageSpec(PackageSite site, string owner, string name, string version) {
            Site = site;
            Owner = owner;
            Name = name;
            Version = version;
        }

        /// <summary>"Owner-Name-Version": the package and version, whichever site it is on.</summary>
        internal string Coordinates { get { return $"{Owner}-{Name}" + (Version == null ? "" : "-" + Version); } }

        /// <summary>The same package and version on another site.</summary>
        internal PackageSpec At(PackageSite site) { return new PackageSpec(site, Owner, Name, Version); }

        internal static bool TryParse(string text, out PackageSpec spec) {
            spec = null;
            if (string.IsNullOrWhiteSpace(text) || text.Length > 600) { return false; }
            if (!PackageSite.TrySplit(text.Trim(), out PackageSite site, out string coordinates)) { return false; }
            Match match = (site.Equals(PackageSite.Hexium) ? HexiumCoordinate : Coordinate).Match(coordinates);
            if (!match.Success) { return false; }
            Group version = match.Groups["version"];
            spec = new PackageSpec(site, match.Groups["owner"].Value, match.Groups["name"].Value, version.Success ? version.Value : null);
            return true;
        }

        /// <summary>
        /// The same, for a Mods.yaml entry: a package named without a version takes the entry's own, when that is
        /// one a package can have. False when no exact version comes out of it.
        /// </summary>
        internal static bool TryParseExact(string text, string entryVersion, out PackageSpec spec) {
            if (!TryParse(text, out spec)) { return false; }
            if (spec.Version != null) { return true; }
            if (entryVersion == null || !VersionPart.IsMatch(entryVersion)) { return false; }
            spec = new PackageSpec(spec.Site, spec.Owner, spec.Name, entryVersion);
            return true;
        }

        public override string ToString() { return Site.Prefix + Coordinates; }
    }
}
