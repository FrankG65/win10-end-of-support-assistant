using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Web.Script.Serialization;
using Win10EndOfSupportAssistant.Core;
using static Win10EndOfSupportAssistant.Loc;

namespace Win10EndOfSupportAssistant
{
    public class TweakResult { public string Id; public bool Ok; public string Message; }

    public static class Program
    {
        public const string Repo = "https://github.com/FrankG65/win10-end-of-support-assistant";
        /// <summary>Name des Programms, in beiden Sprachen gleich.</summary>
        public const string AppName = "Win10 End-of-Support Assistant";
        public static string Version { get { var v = Assembly.GetExecutingAssembly().GetName().Version; return v.Major + "." + v.Minor + "." + v.Build; } }

        [STAThread]
        public static int Main(string[] args)
        {
            var a = args.Select(x => x.ToLowerInvariant()).ToList();
            string Arg(string name) { int i = a.IndexOf(name); return i >= 0 && i + 1 < args.Length ? args[i + 1] : null; }
            Load();   // gemerkte Sprache, sonst Englisch
            var lang = Arg("--lang");
            if (lang == "de") German = true; else if (lang == "en") German = false;

            bool cli = a.Contains("--check") || a.Contains("--list") || a.Contains("--apply") || a.Contains("--undo") || a.Contains("--help") || a.Contains("--version");
            if (!cli)
            {
                // Software-Darstellung: zuverlässig auch mit alten oder fehlerhaften Grafiktreibern und in virtuellen Maschinen
                System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.SoftwareOnly;
                var app = new System.Windows.Application();
                app.DispatcherUnhandledException += (s, e) =>
                {
                    System.Windows.MessageBox.Show(e.Exception.Message, AppName);
                    e.Handled = true;
                };
                int page; int.TryParse(Arg("--page") ?? "0", out page);
                return app.Run(new UI.MainWindow(page));
            }

            Native.AttachConsole(-1);
            var outFile = Arg("--out");
            string output; int code = 0;
            try
            {
                if (a.Contains("--help")) output = Help();
                else if (a.Contains("--version")) output = Version;
                else if (a.Contains("--list")) output = ListTweaks();
                else if (a.Contains("--apply") || a.Contains("--undo"))
                {
                    var res = RunTweaks(Split(Arg("--apply")), Split(Arg("--undo")), a.Contains("--restore-point"), a.Contains("--machine-only"));
                    output = new JavaScriptSerializer().Serialize(res);
                    code = res.All(r => r.Ok || r.Id == "restorepoint") ? 0 : 2;
                }
                else
                {
                    var table = BuildTable.Load();
                    if (a.Contains("--online")) try { table = BuildTable.RefreshOnline(); } catch { }
                    var an = Analysis.Run(SystemInfo.Collect(), table);
                    output = a.Contains("--json") ? CheckJson(an) : CheckText(an);
                    code = an.Overall == Level.Bad ? 2 : an.Overall == Level.Warn ? 1 : 0;
                }
            }
            catch (Exception ex) { output = "Fehler / error: " + ex.Message; code = 3; }
            if (outFile != null)
            {
                try { File.WriteAllText(outFile, output, new System.Text.UTF8Encoding(false)); }
                catch (Exception ex) { try { Console.Error.WriteLine("Ausgabedatei nicht schreibbar / cannot write output file: " + ex.Message); } catch { } return 3; }
            }
            else try { Console.OutputEncoding = System.Text.Encoding.UTF8; Console.WriteLine(output); } catch { }
            return code;
        }

        static string[] Split(string s) { return string.IsNullOrEmpty(s) ? new string[0] : s.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries); }

        static string Help()
        {
            return AppName + " " + Version + "\n" +
                T("Ohne Parameter startet die Oberfläche.\n", "Without parameters the user interface starts.\n") +
                "  --check [--json] [--online]   " + T("PC prüfen (Rückgabewert 0 = in Ordnung, 1 = Hinweise, 2 = Handlungsbedarf)\n", "check the PC (exit code 0 = fine, 1 = warnings, 2 = action needed)\n") +
                "  --list                        " + T("alle Einstellungen mit Zustand auflisten\n", "list all settings and their state\n") +
                "  --apply id,id [--restore-point]  " + T("Einstellungen setzen (Systemeinstellungen brauchen Administratorrechte)\n", "apply settings (system settings need administrator rights)\n") +
                "  --undo id,id                  " + T("Einstellungen zurücknehmen\n", "undo settings\n") +
                "  --out <Datei>                 " + T("Ausgabe in eine Datei schreiben\n", "write output to a file\n") +
                "  --lang de|en                  " + T("Sprache für diesen Aufruf (Voreinstellung: Englisch oder die in der Oberfläche gewählte Sprache)\n", "language for this call (default: English, or the language chosen in the user interface)\n");
        }

        static string ListTweaks()
        {
            var s = SystemInfo.Collect();
            var rows = Tweaks.Catalog().Select(t => new Dictionary<string, object> {
                { "id", t.Id }, { "category", t.Category.ToString() }, { "title", t.Title }, { "description", t.Description }, { "risk", t.RiskNote ?? "" }, { "recommended", t.Recommended },
                { "machine", t.Machine }, { "applied", Tweaks.IsApplied(t, s) }, { "equivalent", t.Equivalent } });
            return new JavaScriptSerializer().Serialize(rows);
        }

        /// <summary>Führt Einstellungen in diesem Prozess aus (mit den Rechten dieses Prozesses).</summary>
        public static List<TweakResult> RunTweaks(string[] apply, string[] undo, bool restorePoint, bool machineOnly)
        {
            var cat = Tweaks.Catalog().ToDictionary(t => t.Id, StringComparer.OrdinalIgnoreCase);
            var res = new List<TweakResult>();
            if (restorePoint)
            {
                bool rp = Tweaks.CreateRestorePoint(AppName);
                res.Add(new TweakResult { Id = "restorepoint", Ok = rp, Message = rp
                    ? T("Wiederherstellungspunkt angefordert (Windows legt höchstens einen pro 24 Stunden an).", "Restore point requested (Windows creates at most one per 24 hours).")
                    : T("Es konnte kein Wiederherstellungspunkt angelegt werden. Vermutlich ist der Computerschutz für Laufwerk C: ausgeschaltet. Die Einstellungen wurden trotzdem gesichert und lassen sich einzeln zurücknehmen.", "No restore point could be created. System protection for drive C: is probably switched off. The settings were still backed up and can be undone individually.") });
            }
            foreach (var pair in apply.Select(id => new { id, undo = false }).Concat(undo.Select(id => new { id, undo = true })))
            {
                Tweak t;
                if (!cat.TryGetValue(pair.id, out t)) { res.Add(new TweakResult { Id = pair.id, Ok = false, Message = "unbekannt / unknown" }); continue; }
                if (machineOnly && !t.Machine) continue;
                try { var m = pair.undo ? Tweaks.Undo(t) : Tweaks.Apply(t); res.Add(new TweakResult { Id = t.Id, Ok = true, Message = m }); }
                catch (UnauthorizedAccessException) { res.Add(new TweakResult { Id = t.Id, Ok = false, Message = T("Administratorrechte nötig", "administrator rights required") }); }
                catch (System.Security.SecurityException) { res.Add(new TweakResult { Id = t.Id, Ok = false, Message = T("Administratorrechte nötig", "administrator rights required") }); }
                catch (Exception ex) { res.Add(new TweakResult { Id = t.Id, Ok = false, Message = ex.Message }); }
            }
            return res;
        }

        /// <summary>Startet dieses Programm mit Administratorrechten (Rückfrage der Benutzerkontensteuerung) für die Systemeinstellungen.</summary>
        public static List<TweakResult> RunElevated(string[] apply, string[] undo, bool restorePoint)
        {
            var tmp = Path.Combine(Path.GetTempPath(), "win10-eos-assistant-" + Guid.NewGuid().ToString("N") + ".json");
            var args = "--machine-only --out \"" + tmp + "\" --lang " + (German ? "de" : "en") +
                (apply.Length > 0 ? " --apply " + string.Join(",", apply) : "") + (undo.Length > 0 ? " --undo " + string.Join(",", undo) : "") + (restorePoint ? " --restore-point" : "");
            if (apply.Length == 0 && undo.Length == 0) return new List<TweakResult>();
            var psi = new ProcessStartInfo(Assembly.GetExecutingAssembly().Location, args) { UseShellExecute = true, Verb = "runas", WindowStyle = ProcessWindowStyle.Hidden };
            try
            {
                using (var p = Process.Start(psi)) p.WaitForExit();
                var res = new JavaScriptSerializer().Deserialize<List<TweakResult>>(File.ReadAllText(tmp));
                try { File.Delete(tmp); } catch { }
                return res;
            }
            catch (System.ComponentModel.Win32Exception)
            {
                return apply.Concat(undo).Select(id => new TweakResult { Id = id, Ok = false, Message = T("Abgebrochen: Administratorrechte wurden nicht erteilt.", "Cancelled: administrator rights were not granted.") }).ToList();
            }
        }

        public static string CheckText(Analysis an)
        {
            var sb = new System.Text.StringBuilder();
            var s = an.Sys;
            sb.AppendLine(AppName + " " + Version + " – " + Date(an.Today));
            sb.AppendLine(s.ProductName + " " + s.DisplayVersion + " (Build " + s.Build + "." + s.Ubr + ", " + s.EditionId + ")");
            sb.AppendLine();
            sb.AppendLine("== " + an.Headline + " ==");
            sb.AppendLine(an.SubHeadline);
            sb.AppendLine();
            foreach (var f in an.Findings.OrderByDescending(f => f.Level))
            {
                var mark = f.Level == Level.Ok ? "[OK]  " : f.Level == Level.Info ? "[i]   " : f.Level == Level.Warn ? "[!]   " : "[!!]  ";
                sb.AppendLine(mark + f.Title);
                sb.AppendLine("      " + f.Text);
            }
            return sb.ToString();
        }

        public static string CheckJson(Analysis an)
        {
            var s = an.Sys;
            var d = new Dictionary<string, object> {
                { "version", Version }, { "overall", an.Overall.ToString() }, { "headline", an.Headline },
                { "esu", an.Esu.ToString() }, { "patch", an.Patch.ToString() }, { "missedPatchdays", an.MissedPatchdays },
                { "latestKnownUbr", an.Table.Latest.Ubr }, { "tableDate", an.Table.Stand.ToString("yyyy-MM-dd") },
                { "daysToEsuEnd", an.DaysToEsuEnd }, { "win11", an.Win11 }, { "win11Reasons", an.Win11Reasons },
                { "system", new Dictionary<string, object> {
                    { "product", s.ProductName }, { "edition", s.EditionId }, { "displayVersion", s.DisplayVersion }, { "build", s.Build }, { "ubr", s.Ubr },
                    { "domainJoined", s.DomainJoined }, { "elevated", s.IsElevated }, { "userIsAdmin", s.UserIsAdmin }, { "microsoftAccount", s.MicrosoftAccountLogon },
                    { "esuEligibility", s.EsuEligibility }, { "esuResult", s.EsuResult }, { "esuDeviceStatus", s.EsuDeviceStatus }, { "esuComponents", s.EsuComponentsPresent },
                    { "commercialEsuYear", s.CommercialEsuYear }, { "defenderEnabled", s.DefenderEnabled }, { "realTimeProtection", s.RealTimeProtection },
                    { "tamperProtection", s.TamperProtection }, { "signatureAgeDays", s.SignatureAgeDays }, { "puaProtection", s.PuaProtection },
                    { "asrRules", s.AsrRules }, { "thirdPartyAntivirus", s.ThirdPartyAntivirus }, { "secureBoot", s.SecureBootEnabled }, { "uefiCa2023", s.UefiCa2023Status },
                    { "uefi", s.IsUefi }, { "tpm", s.TpmState }, { "zeroPatch", s.ZeroPatchInstalled }, { "firewallAllOn", s.FirewallAllOn }, { "uac", s.UacEnabled },
                    { "smb1", s.Smb1State }, { "psv2", s.PsV2State }, { "cpu", s.CpuName }, { "ramGb", Math.Round(s.RamGb, 1) }, { "sse42", s.Sse42 },
                    { "lastUpdate", s.LastUpdateInstalled == null ? null : s.LastUpdateInstalled.Value.ToString("yyyy-MM-dd") }, { "lastUpdateTitle", s.LastUpdateTitle } } },
                { "findings", an.Findings.Select(f => new Dictionary<string, object> { { "id", f.Id }, { "level", f.Level.ToString() }, { "title", f.Title }, { "text", f.Text } }).ToList() } };
            return new JavaScriptSerializer().Serialize(d);
        }
    }
}
