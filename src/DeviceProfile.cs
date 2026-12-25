using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace ChanganApp
{
    public sealed class DeviceProfile
    {
        // Keep optional output separate from the model and authentication responses.
        public const string Marker = "__735_INFO__";
        public const string Query = "echo " + Marker +
            "; echo API=$(getprop ro.build.version.sdk)" +
            "; echo ABI=$(getprop ro.product.cpu.abilist)" +
            "; echo PRIMARY=$(getprop ro.product.cpu.abi)" +
            "; grep MemTotal /proc/meminfo; wm size; wm density; df -k /data; echo __735_END__";

        public int? Api { get; private set; }
        public string Abis { get; private set; }
        public bool PrimaryOnly { get; private set; }
        public long? RamKiB { get; private set; }
        public long? FreeKiB { get; private set; }
        public string Resolution { get; private set; }
        public int? Dpi { get; private set; }

        static string Capture(string text, string pattern)
        {
            Match m = Regex.Match(text, pattern, RegexOptions.Multiline);
            return m.Success ? m.Groups[1].Value : null;
        }

        static long? Positive(string value)
        {
            long n;
            return long.TryParse(value, out n) && n > 0 ? (long?)n : null;
        }

        static int? Number(string value)
        {
            int n;
            return int.TryParse(value, out n) && n > 0 ? (int?)n : null;
        }

        public static DeviceProfile Parse(string response)
        {
            var profile = new DeviceProfile();
            string text = (response ?? "").Replace("\r", "");
            int start = text.IndexOf(Marker, StringComparison.Ordinal);
            if (start < 0) return profile;
            text = text.Substring(start);
            profile.Api = Number(Capture(text, @"^API=(\d+)$"));
            profile.Abis = Capture(text, @"^ABI=([a-zA-Z0-9_-]+(?:,[a-zA-Z0-9_-]+)*)$");
            if (profile.Abis == null)
            {
                profile.Abis = Capture(text, @"^PRIMARY=([a-zA-Z0-9_-]+)$");
                profile.PrimaryOnly = profile.Abis != null;
            }
            profile.RamKiB = Positive(Capture(text, @"^MemTotal:[ \t]+(\d+)[ \t]+kB"));
            profile.FreeKiB = Positive(Capture(text, @"^\S+[ \t]+\d+[ \t]+\d+[ \t]+(\d+)[ \t]+\d+%[ \t]+/data/?[ \t]*$"));
            if (Capture(text, @"^\S+[ \t]+\d+[ \t]+\d+[ \t]+(0)[ \t]+\d+%[ \t]+/data/?[ \t]*$") != null) profile.FreeKiB = 0;
            profile.Resolution = Capture(text, @"^Override size: (\d+x\d+)") ?? Capture(text, @"^Physical size: (\d+x\d+)");
            profile.Dpi = Number(Capture(text, @"^Override density: (\d+)") ?? Capture(text, @"^Physical density: (\d+)"));
            return profile;
        }

        public string Describe(Func<string,string> t)
        {
            string unknown = t("ProfileUnknown");
            Func<long?,string> size = k => k.HasValue ? (k.Value / 1048576.0).ToString("0.##", CultureInfo.InvariantCulture) + " GiB" : unknown;
            return "API " + (Api.HasValue ? Api.ToString() : unknown) + " · ABI " + (Abis ?? unknown)
                + (PrimaryOnly ? " (" + t("PrimaryAbi") + ")" : "") + "\nRAM " + size(RamKiB)
                + " · " + t("ProfileFree") + " " + size(FreeKiB) + "\n"
                + (Resolution ?? unknown) + " · DPI " + (Dpi.HasValue ? Dpi.ToString() : unknown);
        }
    }
}