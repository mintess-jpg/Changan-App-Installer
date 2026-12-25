using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text;

namespace ChanganApp
{
    /// <summary>One application installed on the head unit.</summary>
    public sealed class InstalledApp : INotifyPropertyChanged
    {
        private string _name;

        public string Package { get; set; }
        public string ApkPath { get; set; }
        public bool IsSystem { get; set; }

        public string Badge
        {
            get { return IsSystem ? AppCatalog.SystemBadge : ""; }
        }

        public string BadgeVisibility
        {
            get { return IsSystem ? "Visible" : "Collapsed"; }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name == value) return;
                _name = value;
                Raise("Name");
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void Raise(string prop)
        {
            var handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(prop));
        }
    }

    public static class AppCatalog
    {
        /// <summary>Localized "SYSTEM" chip text for system packages.</summary>
        public static string SystemBadge = "SYSTEM";

        /// <summary>Parses "package:/data/app/x/base.apk=com.foo" lines.</summary>
        public static List<InstalledApp> ParsePmList(string stdout)
        {
            var list = new List<InstalledApp>();
            if (string.IsNullOrEmpty(stdout)) return list;

            foreach (string raw in stdout.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                string line = raw.Trim();
                if (!line.StartsWith("package:", StringComparison.Ordinal)) continue;
                line = line.Substring(8);

                string apk = null;
                string pkg = line;
                int eq = line.LastIndexOf('=');
                if (eq > 0)
                {
                    apk = line.Substring(0, eq);
                    pkg = line.Substring(eq + 1);
                }
                pkg = pkg.Trim();
                if (pkg.Length == 0) continue;

                list.Add(new InstalledApp
                {
                    Package = pkg,
                    ApkPath = apk,
                    Name = Prettify(pkg),
                    IsSystem = IsSystemPackage(apk)
                });
            }
            list.Sort(delegate(InstalledApp a, InstalledApp b)
            {
                return string.Compare(a.Package, b.Package, StringComparison.OrdinalIgnoreCase);
            });
            return list;
        }

        private static bool IsSystemPackage(string apkPath)
        {
            if (string.IsNullOrEmpty(apkPath)) return false;
            return apkPath.StartsWith("/system/", StringComparison.OrdinalIgnoreCase)
                || apkPath.StartsWith("/product/", StringComparison.OrdinalIgnoreCase)
                || apkPath.StartsWith("/vendor/", StringComparison.OrdinalIgnoreCase)
                || apkPath.StartsWith("/oem/", StringComparison.OrdinalIgnoreCase)
                || apkPath.StartsWith("/apex/", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Turns com.example.my_app into "My App" when no real label is available.</summary>
        public static string Prettify(string pkg)
        {
            if (string.IsNullOrEmpty(pkg)) return pkg;

            string[] parts = pkg.Split('.');
            string last = parts.Length > 1 ? parts[parts.Length - 1] : pkg;
            if (last.Length == 0) last = pkg;

            var sb = new StringBuilder(last.Length + 4);
            bool upper = true;
            foreach (char ch in last)
            {
                if (ch == '_' || ch == '-' || ch == ' ')
                {
                    if (sb.Length > 0) sb.Append(' ');
                    upper = true;
                    continue;
                }
                sb.Append(upper ? char.ToUpperInvariant(ch) : ch);
                upper = false;
            }
            return sb.ToString();
        }

        // ------------------------------------------------------------ label cache

        public static Dictionary<string, string> LoadLabelCache(string path)
        {
            var cache = new Dictionary<string, string>(StringComparer.Ordinal);
            try
            {
                if (!File.Exists(path)) return cache;
                foreach (string line in File.ReadAllLines(path, Encoding.UTF8))
                {
                    int tab = line.IndexOf('\t');
                    if (tab <= 0) continue;
                    string pkg = line.Substring(0, tab);
                    string label = line.Substring(tab + 1);
                    if (pkg.Length > 0) cache[pkg] = label;
                }
            }
            catch { }
            return cache;
        }

        public static void SaveLabelCache(string path, Dictionary<string, string> cache)
        {
            try
            {
                var sb = new StringBuilder();
                foreach (var kv in cache)
                {
                    sb.Append(kv.Key);
                    sb.Append('\t');
                    sb.Append(kv.Value.Replace("\t", " ").Replace("\r", " ").Replace("\n", " "));
                    sb.Append('\n');
                }
                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }
    }
}
