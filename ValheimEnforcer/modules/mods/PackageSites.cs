using System.Collections.Generic;
using ValheimEnforcer.common;

namespace ValheimEnforcer.modules.mods {

    /// <summary>The sites this server may contact: Thunderstore, Hexium with UseHexium on, and its StrataHosts.</summary>
    internal static class PackageSites {

        private static List<PackageSite> enabled;

        /// <summary>
        /// In the order they are searched, Thunderstore first. Main thread; each call is a copy a worker can keep.
        /// </summary>
        internal static List<PackageSite> Enabled() {
            if (enabled == null) {
                enabled = new List<PackageSite> { PackageSite.Thunderstore };
                if (ValConfig.UseHexium.Value) { enabled.Add(PackageSite.Hexium); }
                enabled.AddRange(PackageSite.ParseHosts(ValConfig.StrataHosts.Value, out List<string> unreadable));
                if (unreadable.Count > 0) {
                    Logger.LogWarning($"StrataHosts: ignoring {string.Join(", ", unreadable.ToArray())}. Write each host as 'mods.example.com', with a port if it needs one and no path, separated by commas. Only https is used, except for localhost.");
                }
            }
            return new List<PackageSite>(enabled);
        }

        /// <summary>The settings changed: packages that could not be found may be on a site allowed just now.</summary>
        internal static void SettingsChanged() {
            enabled = null;
            ThunderstoreResolver.SitesChanged();
        }
    }
}
