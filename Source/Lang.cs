// Zen Snip & OCR - Language Helper (EN / TR)
// Developer: Serkan ŞENTÜRK
// Copyright © 2026 Serkan ŞENTÜRK. All Rights Reserved.

using System;
using System.Globalization;
using System.IO;

namespace ZenSnip
{
    public static class Lang
    {
        private static string _code;
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ZenSnip",
            "lang.txt");

        static Lang()
        {
            Load();
        }

        public static string Code
        {
            get { return _code; }
        }

        public static bool IsTr
        {
            get { return _code == "tr"; }
        }

        public static void Load()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string saved = File.ReadAllText(ConfigPath).Trim().ToLowerInvariant();
                    if (saved == "en" || saved == "tr")
                    {
                        _code = saved;
                        return;
                    }
                }
            }
            catch { }

            string ui = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
            _code = string.Equals(ui, "tr", StringComparison.OrdinalIgnoreCase) ? "tr" : "en";
        }

        public static void Set(string code)
        {
            if (code != "en" && code != "tr") return;
            _code = code;
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                File.WriteAllText(ConfigPath, _code);
            }
            catch { }
        }

        public static void Toggle()
        {
            Set(_code == "tr" ? "en" : "tr");
        }

        public static string T(string en, string tr)
        {
            return _code == "tr" ? tr : en;
        }
    }
}
