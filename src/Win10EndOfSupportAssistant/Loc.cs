using Microsoft.Win32;

namespace Win10EndOfSupportAssistant
{
    /// <summary>Zweisprachige Texte: T("Deutsch", "English"). Voreingestellt ist Englisch; die Wahl des Benutzers wird gemerkt.</summary>
    public static class Loc
    {
        const string Key = @"Software\Win10EndOfSupportAssistant";
        public static bool German;

        public static string T(string de, string en) { return German ? de : en; }
        public static string Date(System.DateTime d) { return German ? d.ToString("dd.MM.yyyy") : d.ToString("yyyy-MM-dd"); }

        /// <summary>Liest die gemerkte Sprache (HKCU, nur dieser eine Wert). Ohne Eintrag gilt Englisch.</summary>
        public static void Load()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(Key))
                    German = k != null && string.Equals(System.Convert.ToString(k.GetValue("Language")), "de", System.StringComparison.OrdinalIgnoreCase);
            }
            catch { German = false; }
        }

        /// <summary>Merkt sich die gewählte Sprache für den nächsten Start.</summary>
        public static void Save()
        {
            try { using (var k = Registry.CurrentUser.CreateSubKey(Key)) k.SetValue("Language", German ? "de" : "en", RegistryValueKind.String); }
            catch { /* ohne Schreibrecht gilt die Wahl nur für diese Sitzung */ }
        }
    }
}
