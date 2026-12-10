using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Management;
using System.Web.Script.Serialization;
using Microsoft.Win32;
using static Win10EndOfSupportAssistant.Loc;

namespace Win10EndOfSupportAssistant.Core
{
    public enum TweakCategory { Upgrade, Ads, Privacy, Security }
    public enum TweakKind { Registry, DefenderPua, DefenderAsr, Feature, Tasks }

    public class RegValue
    {
        public bool Machine; public string Path, Name; public object Value; // int = DWORD, string = REG_SZ
        public RegValue(bool machine, string path, string name, object value) { Machine = machine; Path = path; Name = name; Value = value; }
        public string Display { get { return (Machine ? "HKLM\\" : "HKCU\\") + Path + " → " + Name + " = " + Value; } }
    }

    public class Tweak
    {
        public string Id, Title, Description, RiskNote, Equivalent;
        public TweakCategory Category; public TweakKind Kind = TweakKind.Registry;
        public bool Recommended = true, Machine, NeedsRestart;
        public List<RegValue> Values = new List<RegValue>();
        public string Feature; public string[] AsrIds;
        public string TaskFolder; // Ordner der Aufgabenplanung, dessen Aufgaben abgeschaltet werden
    }

    /// <summary>Katalog umkehrbarer Einstellungen. Vor jeder Änderung wird der alte Zustand gesichert.</summary>
    public static class Tweaks
    {
        const string CDM = @"Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager";
        const string CV = @"Software\Microsoft\Windows\CurrentVersion\";
        public static readonly string[] StandardAsr = {
            "56a863a9-875e-4185-98a7-b882c64b5ce5", "9e6c4e1f-7d60-472f-ba1a-a39ef669e4b2", "e6db77e5-3df2-4cf1-b95a-636979351e5b" };

        static Tweak Reg(string id, TweakCategory c, bool rec, string title, string desc, string risk, params RegValue[] v)
        {
            var t = new Tweak { Id = id, Category = c, Recommended = rec, Title = title, Description = desc, RiskNote = risk };
            t.Values.AddRange(v); t.Machine = v.Any(x => x.Machine);
            t.Equivalent = string.Join("\n", v.Select(x => x.Display));
            return t;
        }
        static RegValue U(string path, string name, object value) { return new RegValue(false, path, name, value); }
        static RegValue M(string path, string name, object value) { return new RegValue(true, path, name, value); }

        public static List<Tweak> Catalog()
        {
            var l = new List<Tweak>();
            // ---------------- Upgrade-Hinweise
            l.Add(Reg("stay22h2", TweakCategory.Upgrade, true,
                T("Bei Windows 10 bleiben (kein Upgrade-Angebot auf Windows 11)", "Stay on Windows 10 (no upgrade offer to Windows 11)"),
                T("Legt Windows 10 22H2 als Zielversion fest. Windows Update bietet das Upgrade auf Windows 11 dann nicht mehr an. Sicherheitsupdates kommen weiter.", "Pins Windows 10 22H2 as the target version. Windows Update then no longer offers the upgrade to Windows 11. Security updates keep coming."),
                T("Von Microsoft für Pro dokumentiert; auf Home wirkt es laut Praxisberichten ebenfalls. Vollbild-Werbung für neue PCs verhindert es nicht.", "Documented by Microsoft for Pro; reported to work on Home as well. It does not stop full-screen ads for new PCs."),
                M(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", "ProductVersion", "Windows 10"),
                M(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", "TargetReleaseVersion", 1),
                M(@"SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate", "TargetReleaseVersionInfo", "22H2")));
            l.Add(Reg("scoobe", TweakCategory.Upgrade, true,
                T("„Einrichtung Ihres Geräts abschließen“ nicht mehr anzeigen", "Stop “Let's finish setting up your device”"),
                T("Schaltet den Vollbild-Dialog ab, der nach Updates für Microsoft-Dienste wirbt.", "Turns off the full-screen dialog that promotes Microsoft services after updates."), "",
                U(CV + "UserProfileEngagement", "ScoobeSystemSettingEnabled", 0)));
            l.Add(Reg("welcome", TweakCategory.Upgrade, true,
                T("Willkommensseite nach Updates abschalten", "Turn off the welcome experience after updates"),
                T("Windows zeigt nach Updates keine „Neuigkeiten“-Seite mehr.", "Windows no longer shows a “what's new” page after updates."), "",
                U(CDM, "SubscribedContent-310093Enabled", 0)));
            l.Add(new Tweak { Id = "ruxim", Category = TweakCategory.Upgrade, Kind = TweakKind.Tasks, Machine = true, Recommended = false,
                TaskFolder = @"\Microsoft\Windows\WindowsUpdate\RUXIM",
                Title = T("Kampagnen-Einblendungen von Windows Update abschalten (RUXIM)", "Turn off Windows Update campaign pop-ups (RUXIM)"),
                Description = T("Schaltet den Windows-Baustein RUXIM ab, der mit dem Update KB5001716 kommt. Über ihn blendet Windows laut Microsoft Hinweise zum Supportende und zu fehlenden Hardware-Voraussetzungen ein, laut Nutzerberichten auch Vollbild-Werbung.",
                    "Switches off the Windows component RUXIM, which arrives with update KB5001716. According to Microsoft, Windows uses it to show notices about end of support and missing hardware requirements; according to user reports also full-screen ads."),
                RiskNote = T("Von Microsoft nicht dokumentiert. Ob das jede Vollbild-Werbung verhindert, ließ sich in den Tests nicht nachweisen; nach Nutzerberichten kommen manche Einblendungen auf anderem Weg. Auch berechtigte Hinweise von Windows Update entfallen. Ein Update des Bausteins schaltet ihn wieder ein; diese Seite zeigt dann wieder „nicht aktiv“.",
                    "Not documented by Microsoft. Whether this stops every full-screen ad could not be proven in the tests; according to user reports some pop-ups arrive another way. Legitimate Windows Update notices are suppressed too. An update of the component switches it back on; this page then shows “not active” again."),
                Equivalent = "schtasks /change /tn \"\\Microsoft\\Windows\\WindowsUpdate\\RUXIM\\PLUGScheduler\" /disable" });
            // ---------------- Werbung
            l.Add(Reg("startads", TweakCategory.Ads, true, T("App-Vorschläge im Startmenü abschalten", "Turn off app suggestions in the Start menu"),
                T("Entfernt die beworbenen Apps aus dem Startmenü.", "Removes promoted apps from the Start menu."), "",
                U(CDM, "SubscribedContent-338388Enabled", 0), U(CDM, "SystemPaneSuggestionsEnabled", 0)));
            l.Add(Reg("tips", TweakCategory.Ads, true, T("Tipps, Tricks und Vorschläge abschalten", "Turn off tips, tricks and suggestions"),
                T("Keine Hinweis-Benachrichtigungen von Windows mehr.", "No more hint notifications from Windows."), "",
                U(CDM, "SubscribedContent-338389Enabled", 0), U(CDM, "SoftLandingEnabled", 0)));
            l.Add(Reg("settingsads", TweakCategory.Ads, true, T("Vorschläge in den Einstellungen abschalten", "Turn off suggestions in Settings"),
                T("Entfernt die Empfehlungen in der Einstellungen-App.", "Removes the recommendations in the Settings app."), "",
                U(CDM, "SubscribedContent-338393Enabled", 0), U(CDM, "SubscribedContent-353694Enabled", 0), U(CDM, "SubscribedContent-353696Enabled", 0)));
            l.Add(Reg("lockscreen", TweakCategory.Ads, true, T("Tipps und Werbung auf dem Sperrbildschirm abschalten", "Turn off tips and ads on the lock screen"),
                T("Der Sperrbildschirm zeigt keine „Wissenswertes“-Einblendungen mehr.", "The lock screen no longer shows “fun facts” overlays."), "",
                U(CDM, "SubscribedContent-338387Enabled", 0), U(CDM, "RotatingLockScreenOverlayEnabled", 0)));
            l.Add(Reg("silentapps", TweakCategory.Ads, true, T("Keine automatisch installierten Apps", "No automatically installed apps"),
                T("Windows installiert keine beworbenen Apps mehr ungefragt. Vorhandene Apps bleiben.", "Windows no longer installs promoted apps unasked. Existing apps stay."), "",
                U(CDM, "SilentInstalledAppsEnabled", 0), U(CDM, "PreInstalledAppsEnabled", 0), U(CDM, "OemPreInstalledAppsEnabled", 0)));
            l.Add(Reg("explorerads", TweakCategory.Ads, true, T("Werbung im Datei-Explorer abschalten", "Turn off ads in File Explorer"),
                T("Keine OneDrive- und Office-Hinweise im Explorer.", "No OneDrive and Office notices in Explorer."), "",
                U(CV + @"Explorer\Advanced", "ShowSyncProviderNotifications", 0)));
            l.Add(Reg("toastads", TweakCategory.Ads, true, T("Werbe-Benachrichtigungen abschalten", "Turn off promotional notifications"),
                T("Schaltet die Benachrichtigungsquelle „Vorschläge“ ab.", "Turns off the “Suggested” notification source."), "",
                U(CV + @"Notifications\Settings\Windows.SystemToast.Suggested", "Enabled", 0)));
            l.Add(Reg("bing", TweakCategory.Ads, false, T("Websuche (Bing) im Startmenü abschalten", "Turn off web search (Bing) in the Start menu"),
                T("Die Suche im Startmenü findet nur noch Programme, Einstellungen und Dateien.", "Start menu search only finds programs, settings and files."),
                T("Die Websuche aus dem Startmenü entfällt.", "Web search from the Start menu is no longer available."),
                U(CV + "Search", "BingSearchEnabled", 0), U(CV + "Search", "CortanaConsent", 0)));
            // ---------------- Datenschutz
            l.Add(Reg("adid", TweakCategory.Privacy, true, T("Werbe-ID und maßgeschneiderte Inhalte abschalten", "Turn off advertising ID and tailored experiences"),
                T("Apps dürfen Sie nicht mehr über eine Werbe-ID wiedererkennen; Diagnosedaten werden nicht für Empfehlungen verwendet.", "Apps may no longer recognise you via an advertising ID; diagnostic data is not used for recommendations."), "",
                U(CV + "AdvertisingInfo", "Enabled", 0), U(CV + "Privacy", "TailoredExperiencesWithDiagnosticDataEnabled", 0)));
            l.Add(Reg("telemetry", TweakCategory.Privacy, true, T("Diagnosedaten auf „Erforderlich“ begrenzen", "Limit diagnostic data to “Required”"),
                T("Das ist auf Home und Pro das ehrliche Minimum. Ganz abschalten lässt sich die Übermittlung nur auf Enterprise und Education.", "On Home and Pro this is the honest minimum. Sending can only be switched off entirely on Enterprise and Education."), "",
                M(@"SOFTWARE\Policies\Microsoft\Windows\DataCollection", "AllowTelemetry", 1)));
            // ---------------- Sicherheit
            l.Add(new Tweak { Id = "pua", Category = TweakCategory.Security, Kind = TweakKind.DefenderPua, Machine = true,
                Title = T("Unerwünschte Programme blockieren (Microsoft Defender)", "Block unwanted apps (Microsoft Defender)"),
                Description = T("Auf privaten PCs erkennt Defender Adware und Toolbar-Installer nur, blockiert sie aber nicht. Diese Einstellung schaltet den Schutz scharf.", "On private PCs Defender only detects adware and toolbar installers without blocking them. This setting arms the protection."),
                RiskNote = "", Equivalent = "Set-MpPreference -PUAProtection Enabled" });
            l.Add(Reg("edgepua", TweakCategory.Security, true, T("Unerwünschte Downloads in Microsoft Edge blockieren", "Block unwanted downloads in Microsoft Edge"),
                T("Edge blockiert Downloads von potenziell unerwünschten Programmen.", "Edge blocks downloads of potentially unwanted apps."),
                T("Edge zeigt danach den Hinweis „Von Ihrer Organisation verwaltet“.", "Edge will show “Managed by your organization” afterwards."),
                M(@"SOFTWARE\Policies\Microsoft\Edge", "SmartScreenPuaEnabled", 1)));
            l.Add(new Tweak { Id = "asr", Category = TweakCategory.Security, Kind = TweakKind.DefenderAsr, Machine = true, AsrIds = StandardAsr,
                Title = T("Drei Standard-Schutzregeln von Defender einschalten", "Enable Defender's three standard protection rules"),
                Description = T("Blockiert den Missbrauch verwundbarer Treiber, den Diebstahl von Anmeldedaten aus dem Windows-Speicher und das Einnisten über WMI. Microsoft empfiehlt diese drei Regeln ohne vorherige Tests.", "Blocks abuse of vulnerable drivers, credential theft from Windows memory and persistence via WMI. Microsoft recommends these three rules without prior testing."),
                RiskNote = T("Wirkt nur, solange Microsoft Defender der aktive Virenschutz ist.", "Only effective while Microsoft Defender is the active antivirus."),
                Equivalent = "Add-MpPreference -AttackSurfaceReductionRules_Ids " + string.Join(",", StandardAsr) + " -AttackSurfaceReductionRules_Actions Enabled,Enabled,Enabled" });
            l.Add(Reg("autorun", TweakCategory.Security, true, T("Automatischen Start von Datenträgern abschalten", "Turn off AutoRun for all drives"),
                T("USB-Sticks und CDs starten keine Programme mehr von selbst.", "USB sticks and CDs no longer launch programs by themselves."), "",
                M(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer", "NoDriveTypeAutoRun", 255)));
            l.Add(new Tweak { Id = "smb1", Category = TweakCategory.Security, Kind = TweakKind.Feature, Machine = true, Feature = "SMB1Protocol", NeedsRestart = true,
                Title = T("Veraltetes Netzwerkprotokoll SMBv1 entfernen", "Remove the legacy SMBv1 network protocol"),
                Description = T("SMBv1 ist unsicher und war das Einfallstor für WannaCry.", "SMBv1 is insecure and was the entry point for WannaCry."),
                RiskNote = T("Sehr alte Netzwerkspeicher (NAS), Router-Freigaben und Drucker sind danach eventuell nicht mehr erreichbar. Neustart nötig.", "Very old NAS devices, router shares and printers may no longer be reachable afterwards. Restart required."),
                Equivalent = "dism /online /disable-feature /featurename:SMB1Protocol /norestart" });
            l.Add(new Tweak { Id = "psv2", Category = TweakCategory.Security, Kind = TweakKind.Feature, Machine = true, Feature = "MicrosoftWindowsPowerShellV2Root",
                Title = T("Alte PowerShell 2.0 entfernen", "Remove legacy PowerShell 2.0"),
                Description = T("Angreifer nutzen die alte Version, um Schutzfunktionen der neuen zu umgehen. Die aktuelle PowerShell bleibt erhalten.", "Attackers use the old version to bypass protections of the new one. Current PowerShell stays."),
                RiskNote = "", Equivalent = "dism /online /disable-feature /featurename:MicrosoftWindowsPowerShellV2Root /norestart" });
            l.Add(Reg("wsh", TweakCategory.Security, false, T("Windows Script Host abschalten", "Turn off Windows Script Host"),
                T("Skriptdateien (.vbs, .js) aus E-Mail-Anhängen lassen sich nicht mehr per Doppelklick ausführen.", "Script files (.vbs, .js) from email attachments can no longer be run by double-click."),
                T("Manche Installationsprogramme und ältere Anwendungen brauchen den Script Host und scheitern dann.", "Some installers and older applications need the Script Host and will fail."),
                M(@"SOFTWARE\Microsoft\Windows Script Host\Settings", "Enabled", 0)));
            return l;
        }

        // ------------------------------------------------------------ Zustand lesen
        static RegistryKey Root(bool machine) { return machine ? SystemInfo.Hklm() : SystemInfo.Hkcu(); }

        static bool Same(object current, object wanted)
        {
            if (current == null) return false;
            if (wanted is int) { try { return Convert.ToInt32(current) == (int)wanted; } catch { return false; } }
            return string.Equals(Convert.ToString(current), Convert.ToString(wanted), StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>true = aktiv, false = nicht aktiv, null = hier nicht anwendbar.</summary>
        public static bool? IsApplied(Tweak t, SystemInfo s)
        {
            switch (t.Kind)
            {
                case TweakKind.DefenderPua: return s.DefenderEnabled ? s.PuaProtection == 1 : (bool?)null;
                case TweakKind.DefenderAsr:
                    if (!s.DefenderEnabled) return null;
                    return t.AsrIds.All(id => s.AsrRules.ContainsKey(id) && s.AsrRules[id] == 1);
                case TweakKind.Feature:
                    int st = t.Feature == "SMB1Protocol" ? s.Smb1State : s.PsV2State;
                    return st == -1 ? (bool?)null : st != 1;
                case TweakKind.Tasks:
                    var zustand = TaskStates(t.TaskFolder);
                    return zustand == null || zustand.Count == 0 ? (bool?)null : zustand.Values.All(an => !an);
                default:
                    foreach (var v in t.Values)
                        using (var root = Root(v.Machine))
                        using (var k = root.OpenSubKey(v.Path))
                            if (k == null || !Same(k.GetValue(v.Name), v.Value)) return false;
                    return true;
            }
        }

        // ------------------------------------------------------------ Sicherung
        static string BackupFile(bool machine)
        {
            var dir = Path.Combine(Environment.GetFolderPath(machine ? Environment.SpecialFolder.CommonApplicationData : Environment.SpecialFolder.LocalApplicationData), "Win10EndOfSupportAssistant");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "sicherung.json");
        }
        static Dictionary<string, object> LoadBackup(bool machine)
        {
            try { return new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(BackupFile(machine))) ?? new Dictionary<string, object>(); }
            catch { return new Dictionary<string, object>(); }
        }
        static void SaveBackup(bool machine, Dictionary<string, object> b) { File.WriteAllText(BackupFile(machine), new JavaScriptSerializer().Serialize(b)); }
        public static string BackupLocation(bool machine) { return BackupFile(machine); }
        /// <summary>Hat dieses Programm die Einstellung gesetzt (liegt eine Sicherung vor)?</summary>
        public static bool HasBackup(Tweak t) { return LoadBackup(t.Machine).ContainsKey(t.Id); }
        static int FeatureState(string feature)
        {
            foreach (ManagementObject o in new ManagementObjectSearcher("SELECT InstallState FROM Win32_OptionalFeature WHERE Name='" + feature + "'").Get()) return Convert.ToInt32(o["InstallState"]);
            return -1;
        }

        // ------------------------------------------------------------ Anwenden und Zurücknehmen
        /// <summary>Setzt eine Einstellung. Der vorherige Zustand wird beim ersten Mal gesichert.</summary>
        public static string Apply(Tweak t)
        {
            var backup = LoadBackup(t.Machine);
            bool first = !backup.ContainsKey(t.Id);
            switch (t.Kind)
            {
                case TweakKind.Registry:
                    var saved = new List<object>();
                    foreach (var v in t.Values)
                        using (var root = Root(v.Machine))
                        using (var k = root.CreateSubKey(v.Path))
                        {
                            var old = k.GetValue(v.Name);
                            saved.Add(new Dictionary<string, object> { { "path", v.Path }, { "name", v.Name }, { "existed", old != null },
                                { "isString", old is string }, { "value", old == null ? null : Convert.ToString(old) } });
                            if (v.Value is int) k.SetValue(v.Name, (int)v.Value, RegistryValueKind.DWord);
                            else k.SetValue(v.Name, Convert.ToString(v.Value), RegistryValueKind.String);
                        }
                    if (first) backup[t.Id] = saved;
                    break;
                case TweakKind.DefenderPua:
                    if (first) backup[t.Id] = GetPua();
                    MpInvoke("Set", p => p["PUAProtection"] = (byte)1);
                    if (GetPua() != 1) throw new InvalidOperationException(T("Defender hat die Einstellung nicht übernommen (Manipulationsschutz oder anderer Virenschutz aktiv?).", "Defender did not accept the setting (tamper protection or another antivirus active?)."));
                    break;
                case TweakKind.DefenderAsr:
                    if (first)
                    {
                        var cur = GetAsr();
                        backup[t.Id] = t.AsrIds.ToDictionary(id => id, id => (object)(cur.ContainsKey(id) ? cur[id] : -1));
                    }
                    MpInvoke("Add", p => { p["AttackSurfaceReductionRules_Ids"] = t.AsrIds; p["AttackSurfaceReductionRules_Actions"] = t.AsrIds.Select(_ => (byte)1).ToArray(); });
                    var now = GetAsr();
                    if (!t.AsrIds.All(id => now.ContainsKey(id) && now[id] == 1)) throw new InvalidOperationException(T("Defender hat die Regeln nicht übernommen.", "Defender did not accept the rules."));
                    break;
                case TweakKind.Feature:
                    bool wasOn = FeatureState(t.Feature) == 1;
                    if (first) backup[t.Id] = wasOn ? "enabled" : "disabled";
                    if (wasOn) Dism("/disable-feature", t.Feature);
                    break;
                case TweakKind.Tasks:
                    var vorher = TaskStates(t.TaskFolder);
                    if (vorher == null || vorher.Count == 0) throw new InvalidOperationException(T("Der Baustein ist auf diesem PC nicht vorhanden.", "The component is not present on this PC."));
                    if (first) backup[t.Id] = vorher.Where(kv => kv.Value).Select(kv => (object)kv.Key).ToList();
                    SetTasks(t.TaskFolder, vorher.Keys, false);
                    break;
            }
            SaveBackup(t.Machine, backup);
            return "ok";
        }

        /// <summary>Stellt den gesicherten Zustand wieder her; ohne Sicherung gilt der Windows-Standard.</summary>
        public static string Undo(Tweak t)
        {
            var backup = LoadBackup(t.Machine);
            object b; backup.TryGetValue(t.Id, out b);
            if (b == null) return T("Nicht von diesem Programm gesetzt – nichts zurückzunehmen.", "Not set by this program – nothing to undo.");
            switch (t.Kind)
            {
                case TweakKind.Registry:
                    var list = b as System.Collections.ArrayList;
                    foreach (var v in t.Values)
                        using (var root = Root(v.Machine))
                        using (var k = root.OpenSubKey(v.Path, true))
                        {
                            if (k == null) continue;
                            Dictionary<string, object> old = null;
                            if (list != null) foreach (Dictionary<string, object> d in list)
                                    if (Convert.ToString(d["path"]) == v.Path && Convert.ToString(d["name"]) == v.Name) old = d;
                            if (old != null && Convert.ToBoolean(old["existed"]))
                            {
                                if (Convert.ToBoolean(old["isString"])) k.SetValue(v.Name, Convert.ToString(old["value"]), RegistryValueKind.String);
                                else k.SetValue(v.Name, Convert.ToInt32(old["value"]), RegistryValueKind.DWord);
                            }
                            else k.DeleteValue(v.Name, false);
                        }
                    break;
                case TweakKind.DefenderPua:
                    int prev = b == null ? 2 : Convert.ToInt32(b);
                    if (prev < 0 || prev == 1) prev = 2; // Windows-Standard auf Privatgeräten: Beobachtung
                    MpInvoke("Set", p => p["PUAProtection"] = (byte)prev);
                    break;
                case TweakKind.DefenderAsr:
                    var prevMap = b as Dictionary<string, object>;
                    var remove = new List<string>(); var keepIds = new List<string>(); var keepActs = new List<byte>();
                    foreach (var id in t.AsrIds)
                    {
                        int p = prevMap != null && prevMap.ContainsKey(id) ? Convert.ToInt32(prevMap[id]) : -1;
                        if (p < 0) remove.Add(id); else { keepIds.Add(id); keepActs.Add((byte)p); }
                    }
                    if (remove.Count > 0) MpInvoke("Remove", p => p["AttackSurfaceReductionRules_Ids"] = remove.ToArray());
                    if (keepIds.Count > 0) MpInvoke("Add", p => { p["AttackSurfaceReductionRules_Ids"] = keepIds.ToArray(); p["AttackSurfaceReductionRules_Actions"] = keepActs.ToArray(); });
                    break;
                case TweakKind.Feature:
                    if (Convert.ToString(b) == "enabled") Dism("/enable-feature", t.Feature);
                    break;
                case TweakKind.Tasks:
                    var namen = b as System.Collections.IEnumerable;
                    if (namen != null) SetTasks(t.TaskFolder, namen.Cast<object>().Select(Convert.ToString), true);
                    break;
            }
            backup.Remove(t.Id);
            SaveBackup(t.Machine, backup);
            return "ok";
        }

        // ------------------------------------------------------------ Defender über WMI (dokumentierte Schnittstelle der Defender-Befehle)
        const string MpScope = @"root\Microsoft\Windows\Defender";
        static void MpInvoke(string method, Action<ManagementBaseObject> fill)
        {
            using (var cls = new ManagementClass(MpScope, "MSFT_MpPreference", null))
            {
                var p = cls.GetMethodParameters(method);
                fill(p);
                var r = cls.InvokeMethod(method, p, null);
                var rv = r == null ? 0 : Convert.ToInt32(r["ReturnValue"] ?? 0);
                if (rv != 0) throw new InvalidOperationException("MSFT_MpPreference." + method + " → " + rv);
            }
        }
        static int GetPua()
        {
            foreach (ManagementObject o in new ManagementObjectSearcher(MpScope, "SELECT PUAProtection FROM MSFT_MpPreference").Get()) return Convert.ToInt32(o["PUAProtection"]);
            return -1;
        }
        static Dictionary<string, int> GetAsr()
        {
            var d = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (ManagementObject o in new ManagementObjectSearcher(MpScope, "SELECT * FROM MSFT_MpPreference").Get())
            {
                var ids = o["AttackSurfaceReductionRules_Ids"] as string[]; var acts = o["AttackSurfaceReductionRules_Actions"] as byte[];
                if (ids != null && acts != null) for (int i = 0; i < ids.Length && i < acts.Length; i++) d[ids[i]] = acts[i];
            }
            return d;
        }

        // ------------------------------------------------------------ Aufgabenplanung (Schnittstelle Schedule.Service)
        /// <summary>Aufgaben eines Ordners mit ihrem Zustand (true = eingeschaltet); null, wenn es den Ordner nicht gibt.</summary>
        static Dictionary<string, bool> TaskStates(string folder)
        {
            try
            {
                dynamic svc = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service"));
                svc.Connect();
                dynamic f = svc.GetFolder(folder);
                var d = new Dictionary<string, bool>(StringComparer.OrdinalIgnoreCase);
                foreach (dynamic t in f.GetTasks(1)) d[(string)t.Name] = (bool)t.Enabled;   // 1 = auch versteckte Aufgaben
                return d;
            }
            catch { return null; }
        }
        static void SetTasks(string folder, IEnumerable<string> names, bool enabled)
        {
            dynamic svc = Activator.CreateInstance(Type.GetTypeFromProgID("Schedule.Service"));
            svc.Connect();
            dynamic f = svc.GetFolder(folder);
            foreach (var n in names.ToList())
            {
                try { dynamic t = f.GetTask(n); t.Enabled = enabled; }
                catch (System.IO.FileNotFoundException) { /* Aufgabe gibt es nicht mehr */ }
            }
        }

        static void Dism(string verb, string feature)
        {
            var sys = Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative")
                : Environment.GetFolderPath(Environment.SpecialFolder.System);
            var psi = new ProcessStartInfo(Path.Combine(sys, "dism.exe"), "/online " + verb + " /featurename:" + feature + " /norestart")
            { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
            using (var p = Process.Start(psi))
            {
                p.StandardOutput.ReadToEnd(); p.WaitForExit();
                if (p.ExitCode != 0 && p.ExitCode != 3010) throw new InvalidOperationException("DISM " + p.ExitCode);
            }
        }

        /// <summary>Fordert einen Wiederherstellungspunkt an. Windows legt höchstens einen pro 24 Stunden an.</summary>
        public static bool CreateRestorePoint(string description)
        {
            try
            {
                using (var cls = new ManagementClass(@"root\default", "SystemRestore", null))
                {
                    var p = cls.GetMethodParameters("CreateRestorePoint");
                    p["Description"] = description; p["RestorePointType"] = 12; p["EventType"] = 100;
                    var r = cls.InvokeMethod("CreateRestorePoint", p, null);
                    return Convert.ToInt32(r["ReturnValue"]) == 0;
                }
            }
            catch { return false; }
        }
    }
}
