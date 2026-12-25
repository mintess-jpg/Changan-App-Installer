using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace ChanganApp
{
    public enum InstallSigningMode
    {
        AskEveryTime = 0,
        AlwaysSign = 1,
        AlwaysDirect = 2,
        AlwaysExecOutSign = 3,
        AlwaysExecOutDirect = 4
    }

    public sealed class AppSettings
    {
        public string Language { get; set; }
        public string Accent = "Mint";
        public bool Intro = true;
        public string Vehicle = "";
        public string Theme { get; set; }
        public InstallSigningMode SigningMode { get; set; }
        public bool AutoOpenSignedFolder { get; set; }
        public string AdbPassword { get; set; }
        public string ScreenshotFolder { get; set; }

        public AppSettings()
        {
            Language = "az";
            Theme = "system";
            SigningMode = InstallSigningMode.AskEveryTime;
            AutoOpenSignedFolder = true;
            AdbPassword = "adb36987";
            ScreenshotFolder = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        }

        private static string SettingsPath(string baseDir)
        {
            return Path.Combine(baseDir, "app_settings.json");
        }

        public static AppSettings Load(string baseDir)
        {
            var s = new AppSettings();
            try
            {
                string path = SettingsPath(baseDir);
                if (!File.Exists(path)) return s;
                string json = File.ReadAllText(path, Encoding.UTF8);

                string lang = ReadJsonString(json, "Language");
                if (lang == "az" || lang == "ru" || lang == "en") s.Language = lang;

                string mode = ReadJsonString(json, "SigningMode");
                int modeInt;
                if (int.TryParse(mode, out modeInt) && Enum.IsDefined(typeof(InstallSigningMode), modeInt))
                    s.SigningMode = (InstallSigningMode)modeInt;

                string autoOpen = ReadJsonString(json, "AutoOpenSignedFolder");
                if (autoOpen == "true" || autoOpen == "false")
                    s.AutoOpenSignedFolder = autoOpen == "true";

                string pwd = ReadJsonString(json, "AdbPassword");
                if (!string.IsNullOrEmpty(pwd)) s.AdbPassword = pwd;

                string shotDir = ReadJsonString(json, "ScreenshotFolder");
                if (!string.IsNullOrEmpty(shotDir) && Directory.Exists(shotDir))
                    s.ScreenshotFolder = shotDir;

                s.Accent = ReadJsonString(json, "Accent") ?? "Mint";
                s.Intro = ReadJsonString(json,"Intro") != "false";
                s.Vehicle = ReadJsonString(json, "Vehicle") ?? "";
                string theme = ReadJsonString(json, "Theme");
                if (theme == "light" || theme == "dark" || theme == "system") s.Theme = theme;
            }
            catch { }
            return s;
        }

        public void Save(string baseDir)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("{");
                sb.AppendLine("  \"Intro\": " + (Intro ? "true" : "false") + ",");
                sb.AppendLine("  \"Accent\": \"" + Escape(Accent) + "\",");
                sb.AppendLine("  \"Vehicle\": \"" + Escape(Vehicle) + "\",");
                sb.AppendLine("  \"Language\": \"" + Escape(Language) + "\",");
                sb.AppendLine("  \"SigningMode\": " + ((int)SigningMode) + ",");
                sb.AppendLine("  \"AutoOpenSignedFolder\": " + (AutoOpenSignedFolder ? "true" : "false") + ",");
                sb.AppendLine("  \"AdbPassword\": \"" + Escape(AdbPassword) + "\",");
                sb.AppendLine("  \"ScreenshotFolder\": \"" + Escape(ScreenshotFolder) + "\",");
                sb.AppendLine("  \"Theme\": \"" + Escape(Theme) + "\"");
                sb.AppendLine("}");
                File.WriteAllText(SettingsPath(baseDir), sb.ToString(), Encoding.UTF8);
            }
            catch { }
        }

        private static string Escape(string v)
        {
            return (v ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
        }

        private static string ReadJsonString(string json, string key)
        {
            var m = Regex.Match(json, "\"" + Regex.Escape(key) + "\"\\s*:\\s*(?:\"((?:\\\\.|[^\"\\\\])*)\"|([^,\\r\\n}]+))");
            if (!m.Success) return null;
            if (m.Groups[1].Success)
                return m.Groups[1].Value.Replace("\\\\", "\\").Replace("\\\"", "\"");
            return m.Groups[2].Value.Trim();
        }
    }
}
