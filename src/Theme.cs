using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Win32;

namespace ChanganApp
{
    /// <summary>Semantic color roles for one theme. Every UI color must come from here.</summary>
    public sealed class Palette
    {
        public string Bg, Surface, SurfaceAlt, Sunken, Hover, Selected, Chip, Tile,
                      Border, BorderStrong, BorderFocus,
                      TextPrimary, TextSecondary, TextMuted, TextFaint,
                      Accent, AccentHover, AccentSoft,
                      Primary, PrimaryHover, PrimaryPressed, OnAccent,
                      Success, SuccessStrong, SuccessSoft, Danger, DangerSoft, Warning,
                      DisabledBg, DisabledBorder, DisabledFg,
                      TerminalBg, TerminalText, WindowBorder;
    }

    /// <summary>
    /// "Ember / Ash" design system: warm graphite + ember accent.
    /// Chosen over the stock cyan-SaaS palette: ember reads as an instrument light
    /// against both bone-white and near-black, and it never collides with the
    /// blue Android/system content shown in the tool.
    /// </summary>
    public static class Theme
    {
        public const string ModeSystem = "system";
        public const string ModeLight = "light";
        public const string ModeDark = "dark";

        public const string BrandLogoHex = "#E4632A";

        // Font sources default to installed Windows faces; InitFonts swaps in the bundled
        // Geist / Geist Mono files (loose TTFs in fonts\ next to the exe) when present.
        public static string DisplayFont = "Segoe UI Variable Display, Segoe UI Semibold, Segoe UI";
        public static string BodyFont = "Segoe UI Variable Text, Segoe UI";
        public static string MonoFont = "Cascadia Mono, Consolas";

        /// <summary>
        /// Integer type scale in DIPs. Whole numbers are deliberate: under PerMonitorV2 a
        /// 12.5 DIP glyph lands on a half device pixel at 125 / 150 %, so WPF smears its
        /// stems, and a 1.5 DIP hairline alternates between one and two device pixels.
        /// Keep every UI size on this scale; NormalizeTypography enforces it at runtime.
        /// </summary>
        public static class Type
        {
            public const double Display = 17;
            public const double CardTitle = 15;
            public const double Lead = 14;
            public const double Label = 13;
            public const double Body = 13;
            public const double Small = 12;
            public const double Eyebrow = 11;
            public const double Mono = 12;
            public const double Micro = 10;

            public const double LineBody = 20;
            public const double LineSmall = 18;
            public const double LineMono = 18;
        }

        /// <summary>Shared metrics, so every card, control and hairline sits on the same rhythm.</summary>
        public static class Layout
        {
            public const double Hairline = 1;
            public const double ControlHeight = 34;
            public const double ControlHeightSmall = 30;
            public const double CardRadius = 4;
            public const double ControlRadius = 3;
            public const double ChipRadius = 2;
            public const double CardPadX = 18;
            public const double CardPadY = 14;
            public const double Gap = 12;
        }

        /// <summary>Snaps any size onto the integer type scale (kills 125 / 150 % blur).</summary>
        public static double SnapFontSize(double size)
        {
            if (double.IsNaN(size) || size <= 0) return Type.Body;
            if (size <= 10.6) return Type.Micro;
            if (size <= 11.6) return Type.Eyebrow;
            if (size <= 12.4) return Type.Small;
            if (size <= 13.4) return Type.Body;
            if (size <= 14.4) return Type.Lead;
            if (size <= 15.6) return Type.CardTitle;
            if (size <= 18.2) return Type.Display;
            return Math.Round(size);
        }

        /// <summary>1.5 × the size, rounded — enough leading that descenders never touch the next line.</summary>
        public static double SnapLineHeight(double size)
        {
            return Math.Round(size * 1.5);
        }

        /// <summary>Points the three font roles at the bundled Geist files when they exist.</summary>
        public static void InitFonts(string baseDir)
        {
            try
            {
                string dir = System.IO.Path.Combine(baseDir ?? "", "fonts");
                if (!System.IO.Directory.Exists(dir)) return;
                string root = new Uri(dir.EndsWith("\\") ? dir : dir + "\\").AbsoluteUri;
                string display = root + "#Geist";
                string mono = root + "#Geist Mono";

                // Probe so a missing/corrupt file silently keeps the installed fallbacks.
                var probe = new System.Windows.Media.FontFamily(display);
                var faces = probe.GetTypefaces();
                bool ok = false;
                System.Windows.Media.GlyphTypeface glyph;
                foreach (var face in faces)
                {
                    if (face.TryGetGlyphTypeface(out glyph)) { ok = true; break; }
                }
                if (!ok) return;

                DisplayFont = display;
                BodyFont = display;
                MonoFont = mono;
            }
            catch { }
        }

        public static readonly Palette Light = new Palette
        {
            Bg = "#F4F0E8",
            Surface = "#FFFDF8",
            SurfaceAlt = "#ECE6D9",
            Sunken = "#E4DCCD",
            Hover = "#EDE6D8",
            Selected = "#DFD4BF",
            Chip = "#EFE8DA",
            Tile = "#F2E5D3",
            Border = "#D8CFBE",
            BorderStrong = "#BDAF99",
            BorderFocus = "#A6400E",
            TextPrimary = "#17140F",
            TextSecondary = "#4F483B",
            TextMuted = "#6F6656",
            TextFaint = "#7D7362",
            Accent = "#A6400E",
            AccentHover = "#8A3209",
            AccentSoft = "#F5E2D2",
            Primary = "#A6400E",
            PrimaryHover = "#8A3209",
            PrimaryPressed = "#6F2707",
            OnAccent = "#FFFFFF",
            Success = "#1C6B43",
            SuccessStrong = "#157A46",
            SuccessSoft = "#DEEFE3",
            Danger = "#A32A1F",
            DangerSoft = "#F4DAD4",
            Warning = "#8A5A00",
            DisabledBg = "#EDE6D9",
            DisabledBorder = "#D6CCBA",
            DisabledFg = "#9C9280",
            TerminalBg = "#1A1712",
            TerminalText = "#EDE5D5",
            WindowBorder = "#CFC5B2"
        };

        public static readonly Palette Dark = new Palette
        {
            Bg = "#0D0C0A",
            Surface = "#16140F",
            SurfaceAlt = "#1C1914",
            Sunken = "#100E0B",
            Hover = "#231F17",
            Selected = "#33291B",
            Chip = "#201C15",
            Tile = "#272117",
            Border = "#2C261C",
            BorderStrong = "#463C2B",
            BorderFocus = "#F08A3C",
            TextPrimary = "#F5F0E4",
            TextSecondary = "#B9AE99",
            TextMuted = "#928875",
            TextFaint = "#877D6A",
            Accent = "#F08A3C",
            AccentHover = "#FFA35C",
            AccentSoft = "#33231A",
            Primary = "#F08A3C",
            PrimaryHover = "#FFA35C",
            PrimaryPressed = "#D2701F",
            OnAccent = "#1A1108",
            Success = "#6FD79B",
            SuccessStrong = "#3DBE74",
            SuccessSoft = "#14291E",
            Danger = "#F07A6A",
            DangerSoft = "#33201C",
            Warning = "#E8B84B",
            DisabledBg = "#17140F",
            DisabledBorder = "#2A2419",
            DisabledFg = "#6B6354",
            TerminalBg = "#090806",
            TerminalText = "#EDE5D6",
            WindowBorder = "#322B1F"
        };

        public static bool IsDark = true;
        public static string Mode = ModeSystem;

        public static Palette P
        {
            get { return IsDark ? Dark : Light; }
        }

        public static string BrandHex
        {
            get { return IsDark ? Dark.Accent : Light.Accent; }
        }

        /// <summary>Reads the Windows "app mode" preference (defaults to dark when unknown).</summary>
        public static bool SystemPrefersDark()
        {
            try
            {
                object v = Registry.GetValue(
                    @"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize",
                    "AppsUseLightTheme", 0);
                if (v is int) return (int)v == 0;
            }
            catch { }
            return true;
        }

        public static readonly string[] Accents = { "Mint", "Ember", "Rose", "Gold" };
        private static readonly string[][] Colors = {
            new [] { "#67E7BA", "#92F4CF", "#45BF98", "#14382F", "#00674F", "#00513F", "#004334", "#D2F3E7" },
            new [] { "#F08A3C", "#FFA35C", "#D2701F", "#33231A", "#A6400E", "#8A3209", "#6F2707", "#F5E2D2" },
            new [] { "#FF96AB", "#FFBCCA", "#EC7790", "#40202B", "#A2244B", "#821838", "#68132D", "#FCE1EB" },
            new [] { "#F4C559", "#FFDD89", "#E1AB42", "#3E3016", "#815700", "#684600", "#523600", "#F8EBCB" }
        };
        public static string Swatch(int i) { return Colors[i][IsDark ? 0 : 4]; }
        private static void Tint(Palette p, string[] colors, int offset)
        {
            p.Primary = p.Accent = p.BorderFocus = colors[offset];
            p.PrimaryHover = p.AccentHover = colors[offset+1];
            p.PrimaryPressed = colors[offset+2];
            p.Selected = p.AccentSoft = colors[offset+3];
        }
        public static void Apply(string mode, string accent = "Mint")
        {
            if (mode != ModeLight && mode != ModeDark && mode != ModeSystem)
                mode = ModeSystem;
            var colors = Colors[Math.Max(0, Array.IndexOf(Accents, accent))];
            Tint(Dark, colors, 0);
            Tint(Light, colors, 4);
            Mode = mode;
            IsDark = mode == ModeDark || (mode == ModeSystem && SystemPrefersDark());
        }

        private static readonly Dictionary<string, string> Legacy =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // page / chrome
            { "#0B0D16", "Bg" }, { "#121524", "Bg" },
            { "#232840", "WindowBorder" }, { "#0E111F", "Sunken" }, { "#101220", "Sunken" },
            { "#0E101D", "Sunken" }, { "#090A12", "TerminalBg" },
            // surfaces
            { "#131627", "Surface" }, { "#131626", "Surface" },
            { "#141728", "SurfaceAlt" }, { "#121526", "SurfaceAlt" }, { "#151828", "SurfaceAlt" },
            { "#15192C", "SurfaceAlt" }, { "#171A2E", "SurfaceAlt" }, { "#171B30", "SurfaceAlt" },
            { "#181C30", "SurfaceAlt" }, { "#141725", "DisabledBg" },
            { "#1B2540", "Tile" }, { "#1B2138", "Chip" },
            // interaction fills
            { "#1B2238", "Hover" }, { "#1D223B", "Hover" }, { "#1E2338", "Hover" },
            { "#1E233A", "Hover" }, { "#1E233C", "Hover" }, { "#1E2438", "Hover" },
            { "#222946", "Hover" }, { "#1E2A4A", "Selected" },
            { "#1E243A", "DisabledBorder" }, { "#1F243A", "DisabledBorder" },
            // borders
            { "#20253E", "Border" }, { "#222842", "Border" }, { "#232A45", "Border" },
            { "#262D48", "Border" }, { "#2B3454", "Border" }, { "#2C3454", "Border" },
            { "#272E4C", "BorderStrong" }, { "#2A3250", "BorderStrong" },
            { "#2D3658", "BorderStrong" }, { "#2E3757", "BorderStrong" },
            { "#38436B", "BorderStrong" }, { "#0284C7", "BorderFocus" },
            // text
            { "#F1F5F9", "TextPrimary" }, { "#CBD5E1", "TextPrimary" }, { "#E2E8F0", "TextPrimary" },
            { "#94A3B8", "TextSecondary" }, { "#8892B0", "TextMuted" }, { "#7A82A0", "TextMuted" },
            { "#5B6483", "TextFaint" }, { "#4E5778", "DisabledFg" }, { "#475569", "DisabledFg" },
            { "#FFFFFF", "OnAccent" },
            // brand / semantic
            { "#38BDF8", "Accent" }, { "#60A5FA", "AccentHover" }, { "#0E2238", "AccentSoft" },
            { "#2563EB", "Primary" }, { "#3B82F6", "PrimaryHover" }, { "#1D4ED8", "PrimaryPressed" },
            { "#EF4444", "Danger" }, { "#371B24", "DangerSoft" },
            { "#4ADE80", "Success" }, { "#10B981", "SuccessStrong" }, { "#0E3120", "SuccessSoft" },
            { "#F59E0B", "Warning" }
        };

        private static readonly Regex HexPattern = new Regex("#[0-9A-Fa-f]{6}", RegexOptions.Compiled);

        /// <summary>Maps a legacy role hex (or a token name) to the active theme's color.</summary>
        public static string Resolve(string hexOrToken)
        {
            if (string.IsNullOrEmpty(hexOrToken)) return hexOrToken;
            string token;
            if (hexOrToken[0] != '#')
                token = hexOrToken;
            else if (!Legacy.TryGetValue(hexOrToken, out token))
                return hexOrToken; // unknown color (e.g. flag / brand blue) is left untouched

            Palette p = P;
            switch (token)
            {
                case "Bg": return p.Bg;
                case "Surface": return p.Surface;
                case "SurfaceAlt": return p.SurfaceAlt;
                case "Sunken": return p.Sunken;
                case "Hover": return p.Hover;
                case "Selected": return p.Selected;
                case "Chip": return p.Chip;
                case "Tile": return p.Tile;
                case "Border": return p.Border;
                case "BorderStrong": return p.BorderStrong;
                case "BorderFocus": return p.BorderFocus;
                case "TextPrimary": return p.TextPrimary;
                case "TextSecondary": return p.TextSecondary;
                case "TextMuted": return p.TextMuted;
                case "TextFaint": return p.TextFaint;
                case "Accent": return p.Accent;
                case "AccentHover": return p.AccentHover;
                case "AccentSoft": return p.AccentSoft;
                case "Primary": return p.Primary;
                case "PrimaryHover": return p.PrimaryHover;
                case "PrimaryPressed": return p.PrimaryPressed;
                case "OnAccent": return p.OnAccent;
                case "Success": return p.Success;
                case "SuccessStrong": return p.SuccessStrong;
                case "SuccessSoft": return p.SuccessSoft;
                case "Danger": return p.Danger;
                case "DangerSoft": return p.DangerSoft;
                case "Warning": return p.Warning;
                case "DisabledBg": return p.DisabledBg;
                case "DisabledBorder": return p.DisabledBorder;
                case "DisabledFg": return p.DisabledFg;
                case "TerminalBg": return p.TerminalBg;
                case "TerminalText": return p.TerminalText;
                case "WindowBorder": return p.WindowBorder;
            }
            return hexOrToken;
        }

        /// <summary>Rewrites every #RRGGBB literal in an inline-XAML string to the active theme.</summary>
        public static string ApplyXaml(string xaml)
        {
            if (string.IsNullOrEmpty(xaml)) return xaml;
            return HexPattern.Replace(xaml, delegate(Match m) { return Resolve(m.Value); });
        }
    }
}
