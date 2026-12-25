using System.Text.RegularExpressions;namespace ChanganApp { public sealed partial class MainView { private static readonly string[] Models = {
            "Qiyuan A05","UNI-V","CS55 Plus","Nevo A06","Nevo A07","Nevo Q05",
            "Nevo Q06","Nevo Q07","Nevo E07","UNI-T","UNI-K","UNI-Z",
            "CS35 Plus","CS75 Plus","CS95","Alsvin","Eado Plus","Lamore",
            "Lumin","Hunter","CS85","X5 Plus","X7 Plus","CS15",
            "Deepal G318","Deepal S09","Deepal S07","Deepal S05","CS75 Pro","Eado Max",
            "Deepal L07","Deepal SL03","CS35 Max","F70","UNI-S"
        };
        private static readonly string[] Codes = "A05 UNIV CS55 A06 A07 Q05 Q06 Q07 E07 UNIT UNIK UNIZ CS35 CS75 CS95 ALSVIN EADO LAMORE LUMIN HUNTER CS85 X5 X7 CS15 G318 S09 S07 S05 CS75PRO EADOMAX L07 SL03 CS35MAX F70 UNIS".Split(' ');
        private static int DetectModel(string model)
        {
            string key = Regex.Replace((model ?? "").ToUpperInvariant(), "[^A-Z0-9]", "");
            key = Regex.Replace(key, "^(CHANGAN)?(QIYUAN|NEVO|DEEPAL|OSHAN|OUSHAN)?", "");
            for (int i = Codes.Length - 1; i >= 0; i--)
                if (Regex.IsMatch(key, "^" + Codes[i] + "(PLUS|MAX|PRO|SPORT|EDITION|IDD|PHEV|EV|DM|[0-9]{4})*$")) return i;
            return -1;
        }

         } }
