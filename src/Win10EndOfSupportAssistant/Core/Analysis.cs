using System;
using System.Collections.Generic;
using System.Linq;
using static Win10EndOfSupportAssistant.Loc;

namespace Win10EndOfSupportAssistant.Core
{
    public enum Level { Ok = 0, Info = 1, Warn = 2, Bad = 3 }

    public class Finding
    {
        public string Id, Title, Text, ActionLabel, ActionTarget;
        public Level Level;
        public bool Key; // zählt für die Gesamtampel
    }

    public enum EsuState { NotApplicable, Active, ActiveCommercial, WarnMsa, Expired, Eligible, Ineligible, Unknown }
    public enum PatchState { Current, CurrentTableStale, Behind, PreEndOfSupport, NotApplicable }

    /// <summary>Bewertet die gelesenen Daten und formuliert sie für Laien.</summary>
    public class Analysis
    {
        public SystemInfo Sys; public BuildTable Table; public DateTime Today;
        public EsuState Esu; public PatchState Patch; public int MissedPatchdays;
        public List<Finding> Findings = new List<Finding>();
        public Level Overall; public string Headline, SubHeadline;
        public int Win11; // 0 unmöglich, 1 technisch möglich (nicht unterstützt), 2 voraussichtlich offiziell geeignet
        public List<string> Win11Reasons = new List<string>();

        public int DaysToEsuEnd { get { return (int)(Table.ConsumerEsuEnd - Today.Date).TotalDays; } }
        public int DaysToCertDeadline { get { return (int)(Table.WuCertDeadline - Today.Date).TotalDays; } }

        public static Analysis Run(SystemInfo s, BuildTable t, DateTime? today = null)
        {
            var a = new Analysis { Sys = s, Table = t, Today = today ?? DateTime.Now };
            a.EvalEsu(); a.EvalPatch(); a.EvalWin11(); a.Build();
            return a;
        }

        void EvalEsu()
        {
            var s = Sys;
            if (!s.IsWindows10 || !s.Is22H2) { Esu = EsuState.NotApplicable; return; }
            if (s.CommercialEsuYear > 0) { Esu = EsuState.ActiveCommercial; return; }
            bool ended = Today.Date > Table.ConsumerEsuEnd;
            int e = s.EsuEligibility, d = s.EsuDeviceStatus;
            var active = new[] { 3, 5, 11, 12 };
            if (active.Contains(e) || active.Contains(d)) Esu = ended ? EsuState.Expired : EsuState.Active;
            else if (e == 13 || d == 13) Esu = EsuState.WarnMsa;
            else if (new[] { 4, 6, 14 }.Contains(e)) Esu = EsuState.Expired;
            else if (e == 2) Esu = EsuState.Eligible;
            else if (e == 1) Esu = EsuState.Ineligible;
            else Esu = EsuState.Unknown;
        }

        void EvalPatch()
        {
            var s = Sys;
            if (!s.IsWindows10 || !s.Is22H2) { Patch = PatchState.NotApplicable; return; }
            var latest = Table.Latest;
            MissedPatchdays = Table.MissedPatchdays(s.Ubr);
            if (s.Ubr >= latest.Ubr) Patch = Table.IsStale(Today) ? PatchState.CurrentTableStale : PatchState.Current;
            else if (s.Ubr <= Table.LastRegularUbr) Patch = PatchState.PreEndOfSupport;
            else Patch = PatchState.Behind;
        }

        void EvalWin11()
        {
            var s = Sys; var r = Win11Reasons;
            bool hard = true, official = true;
            if (!s.Is64Bit) { hard = false; r.Add(T("Kein 64-Bit-System.", "Not a 64-bit system.")); }
            if (!s.Sse42) { hard = false; r.Add(T("Der Prozessor kennt SSE4.2/POPCNT nicht. Windows 11 ab Version 24H2 startet damit nicht.", "The CPU lacks SSE4.2/POPCNT. Windows 11 24H2 and later will not boot.")); }
            if (s.RamGb < 3.6) { official = false; r.Add(T("Weniger als 4 GB Arbeitsspeicher.", "Less than 4 GB of RAM.")); }
            if (s.SystemDiskGb > 0 && s.SystemDiskGb < 60) { official = false; r.Add(T("Systemlaufwerk kleiner als 64 GB.", "System drive smaller than 64 GB.")); }
            if (!s.IsUefi) { official = false; r.Add(T("Der PC startet im alten BIOS-Modus statt UEFI. Das lässt sich oft umstellen.", "The PC boots in legacy BIOS mode instead of UEFI. This can often be changed.")); }
            if (s.SecureBootEnabled != true) { official = false; r.Add(T("Secure Boot ist nicht eingeschaltet. Oft ist es nur in der Firmware (BIOS) deaktiviert.", "Secure Boot is not enabled. Often it is just switched off in the firmware (BIOS).")); }
            if (s.TpmState == 0) { official = false; r.Add(T("Kein TPM gefunden. Oft ist es nur in der Firmware abgeschaltet (fTPM/PTT).", "No TPM found. Often it is just disabled in the firmware (fTPM/PTT).")); }
            else if (s.TpmState == 1) { official = false; r.Add(T("Nur TPM 1.2 vorhanden, verlangt wird 2.0.", "Only TPM 1.2 present; 2.0 is required.")); }
            else if (s.TpmState == -1 || s.TpmState == 9) r.Add(T("Die TPM-Version ließ sich ohne Administratorrechte nicht sicher lesen.", "The TPM version could not be read reliably without administrator rights."));
            var cpu = CpuSupported(s.CpuName);
            if (cpu == false) { official = false; r.Add(T("Der Prozessor steht voraussichtlich nicht auf Microsofts Liste (Schätzung anhand des Namens).", "The CPU is probably not on Microsoft's list (estimate based on its name).")); }
            else if (cpu == null) r.Add(T("Ob der Prozessor auf Microsofts Liste steht, konnte nicht eingeschätzt werden.", "Could not estimate whether the CPU is on Microsoft's list."));
            Win11 = !hard ? 0 : official ? 2 : 1;
        }

        /// <summary>Grobe Schätzung anhand des Prozessornamens: Intel ab 8. Generation, AMD ab Ryzen 2000.</summary>
        public static bool? CpuSupported(string name)
        {
            var n = (name ?? "").ToLowerInvariant();
            var m = System.Text.RegularExpressions.Regex.Match(n, @"i[3579]-(\d{4,5})");
            if (m.Success) { var g = m.Groups[1].Value; int gen = g.Length == 5 ? int.Parse(g.Substring(0, 2)) : int.Parse(g.Substring(0, 1)); return gen >= 8; }
            if (n.Contains("core(tm) ultra") || n.Contains("core ultra")) return true;
            m = System.Text.RegularExpressions.Regex.Match(n, @"ryzen\s+(?:threadripper\s+)?(?:pro\s+)?\d?\s*(?:pro\s+)?(\d{4})");
            if (m.Success) return int.Parse(m.Groups[1].Value) >= 2000;
            if (n.Contains("core(tm)2") || n.Contains("pentium(r) 4") || n.Contains("athlon(tm) ii") || n.Contains("phenom") || n.Contains("fx(tm)")) return false;
            return null;
        }

        void Add(string id, Level l, bool key, string title, string text, string label = null, string target = null)
        {
            Findings.Add(new Finding { Id = id, Level = l, Key = key, Title = title, Text = text, ActionLabel = label, ActionTarget = target });
        }

        void Build()
        {
            var s = Sys; var latest = Table.Latest;
            string buildTxt = s.Build + "." + s.Ubr;

            // --- Betriebssystem
            if (!s.IsWindows10)
                Add("os", Level.Info, true, T("Dieser PC läuft nicht mit Windows 10", "This PC does not run Windows 10"),
                    T("Gefunden: ", "Found: ") + s.ProductName + " (Build " + buildTxt + "). " +
                    T("Das Programm ist für Windows 10 gedacht. Die allgemeinen Prüfungen funktionieren trotzdem.", "This program is made for Windows 10. The general checks still work."));
            else if (!s.Is22H2)
                Add("os", Level.Bad, true, T("Veraltete Windows-10-Version", "Outdated Windows 10 version"),
                    T("Installiert ist Version ", "Installed version: ") + s.DisplayVersion + " (Build " + buildTxt + "). " +
                    T("Sicherheitsupdates (ESU) gibt es nur für Version 22H2. Aktualisieren Sie zuerst über Windows Update auf 22H2.", "Security updates (ESU) are only available for version 22H2. Update to 22H2 via Windows Update first."),
                    T("Windows Update öffnen", "Open Windows Update"), "ms-settings:windowsupdate");

            // --- Patchstand
            if (Patch == PatchState.Current)
                Add("patch", Level.Ok, true, T("Windows ist auf dem neuesten Stand", "Windows is up to date"),
                    T("Installiert ist Build ", "Installed build ") + buildTxt + T(". Das entspricht dem neuesten bekannten Update ", ". This matches the latest known update ") +
                    latest.Kb + T(" vom ", " of ") + Date(latest.Date) + ".");
            else if (Patch == PatchState.CurrentTableStale)
                Add("patch", Level.Info, true, T("Stand laut eingebauter Liste aktuell – bitte online abgleichen", "Up to date according to the built-in list – please check online"),
                    T("Installiert ist Build ", "Installed build ") + buildTxt + T(". Die Update-Liste dieses Programms reicht bis ", ". This program's update list ends on ") + Date(latest.Date) +
                    T(". Seitdem gab es vermutlich einen neuen Patchday. Gleichen Sie die Liste online ab oder laden Sie eine neuere Programmversion.", ". There has probably been a newer Patch Tuesday since. Refresh the list online or get a newer version of this program."));
            else if (Patch == PatchState.Behind)
                Add("patch", MissedPatchdays >= 2 ? Level.Bad : Level.Warn, true,
                    MissedPatchdays >= 2 ? T("Es fehlen Sicherheitsupdates", "Security updates are missing") : T("Das neueste Sicherheitsupdate fehlt noch", "The latest security update is not installed yet"),
                    T("Installiert ist Build ", "Installed build ") + buildTxt + T(", aktuell ist ", ", current is ") + "19045." + latest.Ubr + " (" + latest.Kb + T(" vom ", " of ") + Date(latest.Date) + "). " +
                    T("Es fehlen die Updates von ", "Updates missing from ") + MissedPatchdays + T(" Patchday(s). ", " Patch Tuesday(s). ") +
                    (Esu == EsuState.Active || Esu == EsuState.ActiveCommercial
                        ? T("Der PC ist für ESU angemeldet, die Updates kommen aber nicht an. Suchen Sie in Windows Update nach Updates. Hilft das nicht, installieren Sie das Update von Hand aus dem Microsoft Update-Katalog.", "The PC is enrolled in ESU but updates are not arriving. Check for updates in Windows Update. If that does not help, install the update manually from the Microsoft Update Catalog.")
                        : T("Suchen Sie in Windows Update nach Updates.", "Check for updates in Windows Update.")),
                    T("Windows Update öffnen", "Open Windows Update"), "ms-settings:windowsupdate");
            else if (Patch == PatchState.PreEndOfSupport)
                Add("patch", Level.Bad, true, T("Dieser PC erhält keine Sicherheitsupdates mehr", "This PC no longer receives security updates"),
                    T("Installiert ist Build ", "Installed build ") + buildTxt + T(". Das ist der Stand vom Supportende im Oktober 2025 oder älter. Seitdem hat Microsoft ", ". This is the state at end of support in October 2025 or older. Since then Microsoft has released ") +
                    MissedPatchdays + T(" Patchdays mit jeweils Hunderten geschlossenen Sicherheitslücken veröffentlicht, die hier offen sind.", " Patch Tuesdays, each fixing hundreds of vulnerabilities that remain open here."));

            // --- ESU
            string esuEnd = Date(Table.ConsumerEsuEnd);
            switch (Esu)
            {
                case EsuState.Active:
                    Add("esu", Level.Ok, true, T("Für Sicherheitsupdates (ESU) angemeldet", "Enrolled for security updates (ESU)"),
                        T("Der PC ist für die verlängerten Sicherheitsupdates angemeldet. Sie laufen bis ", "This PC is enrolled in Extended Security Updates. They run until ") + esuEnd +
                        T(" (noch ", " (") + DaysToEsuEnd + T(" Tage). ", " days left). ") +
                        (s.EsuEligibility == 11 ? T("Im EWR gilt: Melden Sie sich mindestens alle 60 Tage mit dem Microsoft-Konto an, sonst stoppen die Updates.", "In the EEA: sign in with the Microsoft account at least every 60 days, otherwise updates stop.") : ""));
                    break;
                case EsuState.ActiveCommercial:
                    Add("esu", Level.Ok, true, T("Firmen-ESU aktiv", "Commercial ESU active"),
                        T("Es ist eine ESU-Lizenz für Organisationen aktiv (Jahr ", "An ESU licence for organisations is active (year ") + s.CommercialEsuYear + ").");
                    break;
                case EsuState.WarnMsa:
                    Add("esu", Level.Warn, true, T("ESU: Anmeldung mit dem Microsoft-Konto fehlt", "ESU: Microsoft account sign-in missing"),
                        T("Der PC ist angemeldet, aber das Microsoft-Konto wurde länger nicht benutzt. Nach 60 Tagen ohne Anmeldung stoppt Microsoft die Updates. Melden Sie sich mit dem Microsoft-Konto an Windows an.", "The PC is enrolled, but the Microsoft account has not been used for a while. After 60 days without sign-in Microsoft stops the updates. Sign in to Windows with the Microsoft account."),
                        T("Konto-Einstellungen öffnen", "Open account settings"), "ms-settings:yourinfo");
                    break;
                case EsuState.Expired:
                    Add("esu", Level.Bad, true, T("ESU-Anmeldung abgelaufen", "ESU enrolment expired"),
                        Today.Date > Table.ConsumerEsuEnd
                            ? T("Das ESU-Programm für Privatnutzer endete am ", "The consumer ESU programme ended on ") + esuEnd + T(". Sehen Sie sich die Optionen für die Zeit danach an.", ". Have a look at the options for the time after.")
                            : T("Die Anmeldung ist nicht mehr gültig. Melden Sie den PC neu an.", "The enrolment is no longer valid. Enrol the PC again."),
                        T("ESU-Anmeldung öffnen", "Open ESU enrolment"), "ms-settings:windowsupdate");
                    break;
                case EsuState.Eligible:
                    Add("esu", Level.Bad, true, T("Nicht für Sicherheitsupdates angemeldet", "Not enrolled for security updates"),
                        T("Der PC ist berechtigt, aber noch nicht angemeldet. Die Anmeldung ist bis ", "The PC is eligible but not enrolled yet. Enrolment is open until ") + esuEnd +
                        T(" möglich und im Europäischen Wirtschaftsraum mit Microsoft-Konto kostenlos.", " and free with a Microsoft account in the European Economic Area."),
                        T("ESU-Anmeldung öffnen", "Open ESU enrolment"), "ms-settings:windowsupdate");
                    break;
                case EsuState.Ineligible:
                    Add("esu", Level.Bad, true, T("Windows meldet: nicht für ESU berechtigt", "Windows reports: not eligible for ESU"),
                        T("Grund laut Windows: ", "Reason according to Windows: ") + EsuReason(s.EsuResult));
                    break;
                case EsuState.Unknown:
                    Add("esu", Patch == PatchState.Current ? Level.Info : Level.Bad, true, T("Keine ESU-Anmeldung gefunden", "No ESU enrolment found"),
                        (s.EsuComponentsPresent
                            ? T("Windows hat für dieses Benutzerkonto keinen ESU-Status gespeichert. ", "Windows has stored no ESU status for this user account. ")
                            : T("Die ESU-Bausteine fehlen. Dafür muss Windows 10 22H2 mindestens auf dem Stand vom Oktober 2025 sein. ", "The ESU components are missing. Windows 10 22H2 needs to be at least at the October 2025 level. ")) +
                        T("Öffnen Sie Windows Update und suchen Sie dort den Eintrag „Jetzt registrieren“. Die Anmeldung ist bis ", "Open Windows Update and look for “Enroll now”. Enrolment is open until ") + esuEnd + T(" möglich.", "."),
                        T("Windows Update öffnen", "Open Windows Update"), "ms-settings:windowsupdate");
                    break;
            }

            // --- Stichtage
            if (s.IsWindows10 && Esu != EsuState.Active && Esu != EsuState.ActiveCommercial && DaysToCertDeadline > 0)
                Add("cert", DaysToCertDeadline < 120 ? Level.Bad : Level.Warn, false, T("Stichtag ", "Deadline ") + Date(Table.WuCertDeadline) + T(": Windows Update fällt ohne ESU ganz aus", ": Windows Update stops entirely without ESU"),
                    T("Microsoft tauscht 2027 Zertifikate aus. PCs ohne das Sicherheitsupdate vom Juli 2026 oder neuer verlieren dann den Zugang zu Windows Update. Melden Sie den PC vorher für ESU an und installieren Sie die Updates. Noch ", "Microsoft rotates certificates in 2027. PCs without the July 2026 security update or newer will then lose access to Windows Update. Enrol in ESU and install the updates before that. ") + DaysToCertDeadline + T(" Tage.", " days left."));
            if (s.IsWindows10 && DaysToEsuEnd > 0 && DaysToEsuEnd < 200)
                Add("esuend", Level.Warn, false, T("ESU endet am ", "ESU ends on ") + esuEnd, T("Danach gibt es für Privatnutzer nach heutigem Stand keine Updates mehr. Entscheiden Sie rechtzeitig, wie es weitergeht (Seite „Optionen“).", "After that there will be no more updates for consumers as things stand. Decide in time how to continue (page “Options”)."));

            // --- Virenschutz
            if (s.ThirdPartyAntivirus.Count > 0 && !s.DefenderEnabled)
                Add("av", Level.Info, true, T("Virenschutz eines anderen Herstellers aktiv", "Third-party antivirus active"),
                    string.Join(", ", s.ThirdPartyAntivirus) + T(". Microsoft Defender ist deshalb abgeschaltet. Prüfen Sie im Programm des Herstellers, ob es Windows 10 weiter unterstützt und aktuell ist.", ". Microsoft Defender is therefore switched off. Check in the vendor's program whether it still supports Windows 10 and is up to date."));
            else if (!s.DefenderAvailable || !s.DefenderEnabled)
                Add("av", Level.Bad, true, T("Kein aktiver Virenschutz gefunden", "No active antivirus found"),
                    T("Microsoft Defender ist nicht aktiv, und es wurde kein anderer Virenschutz erkannt.", "Microsoft Defender is not active and no other antivirus was detected."),
                    T("Windows-Sicherheit öffnen", "Open Windows Security"), "windowsdefender:");
            else if (!s.RealTimeProtection)
                Add("av", Level.Bad, true, T("Echtzeitschutz ist ausgeschaltet", "Real-time protection is off"),
                    T("Microsoft Defender läuft, prüft aber Dateien nicht beim Zugriff.", "Microsoft Defender is running but does not scan files on access."),
                    T("Windows-Sicherheit öffnen", "Open Windows Security"), "windowsdefender:");
            else if (s.SignatureAgeDays > 7)
                Add("av", Level.Warn, true, T("Virensignaturen sind veraltet", "Virus definitions are outdated"),
                    T("Die Signaturen von Microsoft Defender sind ", "Microsoft Defender's definitions are ") + s.SignatureAgeDays + T(" Tage alt. Microsoft liefert sie für Windows 10 bis mindestens Oktober 2028.", " days old. Microsoft provides them for Windows 10 until at least October 2028."),
                    T("Windows-Sicherheit öffnen", "Open Windows Security"), "windowsdefender:");
            else
                Add("av", Level.Ok, true, T("Microsoft Defender schützt den PC", "Microsoft Defender protects the PC"),
                    T("Echtzeitschutz ist an, die Signaturen sind ", "Real-time protection is on, definitions are ") + Math.Max(s.SignatureAgeDays, 0) + T(" Tage alt.", " days old.") +
                    (s.TamperProtection ? "" : T(" Der Manipulationsschutz ist aus – schalten Sie ihn in der Windows-Sicherheit ein.", " Tamper protection is off – switch it on in Windows Security.")));

            if (s.DefenderEnabled && s.PuaProtection != 1)
                Add("pua", Level.Warn, false, T("Unerwünschte Programme werden nur beobachtet, nicht blockiert", "Unwanted apps are only audited, not blocked"),
                    T("Der Schutz vor potenziell unerwünschten Programmen (Adware, Toolbars) blockiert nicht. Auf der Seite „Härtung“ lässt er sich mit einem Klick scharf schalten.", "Protection against potentially unwanted apps (adware, toolbars) is not blocking. You can enable it with one click on the “Hardening” page."));

            // --- Weitere Risiken
            if (!s.FirewallAllOn)
                Add("fw", Level.Bad, false, T("Windows-Firewall ist (teilweise) ausgeschaltet", "Windows Firewall is (partly) off"), T("Mindestens ein Firewall-Profil ist deaktiviert.", "At least one firewall profile is disabled."), T("Firewall-Einstellungen öffnen", "Open firewall settings"), "windowsdefender://network");
            if (!s.UacEnabled)
                Add("uac", Level.Bad, false, T("Benutzerkontensteuerung ist ausgeschaltet", "User Account Control is off"), T("Programme können ohne Rückfrage Änderungen am System vornehmen.", "Programs can change the system without asking."));
            if (s.UserIsAdmin)
                Add("admin", Level.Info, false, T("Sie arbeiten mit einem Administrator-Konto", "You are working with an administrator account"),
                    T("Auf einem System mit auslaufendem Support ist ein Standardkonto für den Alltag sicherer: Schadsoftware kann dann weniger anrichten. Legen Sie ein zweites Konto als Administrator an und stufen Sie Ihr Alltagskonto herab.", "On a system nearing the end of its support, a standard account is safer for daily use: malware can do less damage. Create a second administrator account and downgrade your daily account."),
                    T("Konten-Einstellungen öffnen", "Open account settings"), "ms-settings:otherusers");
            if (s.Smb1State == 1)
                Add("smb1", Level.Warn, false, T("Veraltetes Netzwerkprotokoll SMBv1 ist aktiv", "Legacy network protocol SMBv1 is enabled"), T("SMBv1 war das Einfallstor für WannaCry. Es lässt sich auf der Seite „Härtung“ entfernen, sofern kein sehr alter Netzwerkspeicher oder Drucker es braucht.", "SMBv1 was the entry point for WannaCry. It can be removed on the “Hardening” page unless a very old NAS or printer needs it."));
            if (s.OfficeUnsupported != "")
                Add("office", Level.Warn, false, s.OfficeUnsupported + T(" erhält keine Sicherheitsupdates mehr", " no longer receives security updates"), T("Diese Office-Version wird von Microsoft nicht mehr gepflegt, auch nicht mit ESU. Öffnen Sie keine Office-Dateien aus unsicheren Quellen oder wechseln Sie z. B. zu LibreOffice.", "This Office version is no longer maintained by Microsoft, not even with ESU. Do not open Office files from untrusted sources, or switch to e.g. LibreOffice."));
            if (s.SecureBootEnabled == true && s.IsWindows10 && !string.Equals(s.UefiCa2023Status, "Updated", StringComparison.OrdinalIgnoreCase))
                Add("sbcert", Level.Info, false, T("Secure-Boot-Zertifikate von 2023 noch nicht eingespielt", "2023 Secure Boot certificates not installed yet"), T("Die alten Zertifikate von 2011 sind abgelaufen. Der PC startet weiter, erhält aber keine neuen Schutzmaßnahmen für den Startvorgang. Die neuen Zertifikate kommen mit den ESU-Updates.", "The old 2011 certificates have expired. The PC keeps booting but gets no new boot protections. The new certificates arrive with the ESU updates."));
            if (s.ZeroPatchInstalled)
                Add("0patch", Level.Info, false, T("0patch-Agent ist installiert", "0patch Agent is installed"), T("Ob er lizenziert ist und Patches einspielt, sehen Sie in der 0patch-Konsole.", "Whether it is licensed and applying patches is shown in the 0patch Console."));

            // --- Gesamturteil
            var keys = Findings.Where(f => f.Key).ToList();
            Overall = keys.Count == 0 ? Level.Info : keys.Max(f => f.Level);
            if (!s.IsWindows10) { Headline = T("Kein Windows 10", "Not Windows 10"); SubHeadline = s.ProductName; }
            else if (Overall == Level.Bad) { Headline = T("Handlungsbedarf", "Action needed"); SubHeadline = T("Dieser PC ist nicht ausreichend geschützt.", "This PC is not sufficiently protected."); }
            else if (Overall == Level.Warn) { Headline = T("Fast in Ordnung", "Almost fine"); SubHeadline = T("Es gibt Punkte, um die Sie sich kümmern sollten.", "There are points you should take care of."); }
            else { Headline = T("Geschützt bis ", "Protected until ") + esuEnd; SubHeadline = T("Der PC erhält Sicherheitsupdates und ist auf dem aktuellen Stand.", "The PC receives security updates and is up to date."); }
        }

        public static string EsuReason(int r)
        {
            switch (r)
            {
                case 2: return T("Das Programm ist in dieser Region noch nicht oder nicht mehr aktiv.", "The programme is not (or no longer) active in this region.");
                case 3: case 4: case 8: case 9: return T("Das Gerät gilt als Firmengerät (Domäne, Entra/Azure oder Geräteverwaltung). Dafür ist nur das ESU für Organisationen vorgesehen.", "The device counts as a business device (domain, Entra/Azure or device management). Only ESU for organisations applies.");
                case 5: return T("Das Benutzerkonto ist kein Administrator. Melden Sie sich mit einem Administrator-Konto an.", "The user account is not an administrator. Sign in with an administrator account.");
                case 6: return T("Kinderkonten können sich nicht anmelden.", "Child accounts cannot enrol.");
                case 7: return T("In dieser Region wird ESU nicht angeboten.", "ESU is not offered in this region.");
                case 11: return T("Die ESU-Funktion ist auf diesem PC noch nicht freigeschaltet. Installieren Sie alle Updates und starten Sie neu.", "The ESU feature is not enabled on this PC yet. Install all updates and restart.");
                case 12: return T("Es wird ein ESU-Schlüssel für Organisationen verwendet.", "An ESU key for organisations is in use.");
                default: return T("Code ", "Code ") + r + T(" (von Microsoft nicht dokumentiert).", " (not documented by Microsoft).");
            }
        }
    }
}
