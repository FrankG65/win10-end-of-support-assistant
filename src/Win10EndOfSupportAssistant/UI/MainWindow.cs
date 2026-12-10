using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Win10EndOfSupportAssistant.Core;
using static Win10EndOfSupportAssistant.Loc;
using static Win10EndOfSupportAssistant.UI.Ui;

namespace Win10EndOfSupportAssistant.UI
{
    public class MainWindow : Window
    {
        readonly StackPanel _nav = new StackPanel { Margin = new Thickness(0, 8, 0, 0) };
        readonly StackPanel _page = new StackPanel { Margin = new Thickness(34, 28, 34, 34), MaxWidth = 900, HorizontalAlignment = HorizontalAlignment.Left };
        readonly ScrollViewer _scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
        Analysis _an; BuildTable _table; int _current; bool _busy;
        readonly Dictionary<string, CheckBox> _checks = new Dictionary<string, CheckBox>();
        CheckBox _restorePoint;
        static string AppName { get { return Program.AppName; } }
        readonly TextBlock _brand1 = Txt("", 20, true, Brushes.White), _brand2 = Txt("", 20, true, Brushes.White);
        const string AuthorUrl = "https://github.com/FrankG65";
        readonly TextBlock _brandSub = Txt("", 13, false, B("#9FB3D9"), 2);
        readonly TextBlock _foot = Txt("", 12, false, B("#9FB3D9"));
        readonly StackPanel _lang = new StackPanel();

        public MainWindow(int startPage = 0)
        {
            _current = Math.Max(0, Math.Min(5, startPage));
            Title = AppName + " " + Program.Version;
            // Auf kleinen Bildschirmen (alte Notebooks, 1024×768) nicht über den Rand hinausragen
            var area = SystemParameters.WorkArea;
            Width = Math.Min(1120, area.Width); Height = Math.Min(760, area.Height);
            MinWidth = Math.Min(860, area.Width); MinHeight = Math.Min(560, area.Height);
            Background = Bg; FontFamily = new FontFamily("Segoe UI"); WindowStartupLocation = WindowStartupLocation.CenterScreen;
            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(232) });
            g.ColumnDefinitions.Add(new ColumnDefinition());
            var side = new DockPanel { Background = Side };
            var brand = Col(_brand1, _brand2, _brandSub);
            brand.Margin = new Thickness(22, 24, 16, 18);
            DockPanel.SetDock(brand, Dock.Top); side.Children.Add(brand);
            _foot.Margin = new Thickness(22, 0, 0, 16); DockPanel.SetDock(_foot, Dock.Bottom); side.Children.Add(_foot);
            _lang.Margin = new Thickness(22, 0, 16, 14); DockPanel.SetDock(_lang, Dock.Bottom); side.Children.Add(_lang);
            side.Children.Add(_nav);
            g.Children.Add(side);
            // Kopfzeile: Version des Programms und daneben der Autor mit Link zu GitHub
            var kopfText = new TextBlock { FontSize = 13, Foreground = Muted, VerticalAlignment = VerticalAlignment.Center };
            kopfText.Inlines.Add(new System.Windows.Documents.Run("Version " + Program.Version + "   ·   "));
            var autor = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run("FrankG65")) { Foreground = Accent, ToolTip = AuthorUrl };
            autor.Click += (s, e) => Open(AuthorUrl);
            kopfText.Inlines.Add(autor);
            var kopf = new Border { Background = Brushes.White, BorderBrush = Line, BorderThickness = new Thickness(0, 0, 0, 1), Padding = new Thickness(34, 9, 34, 9), Child = kopfText };
            var rechts = new DockPanel();
            DockPanel.SetDock(kopf, Dock.Top); rechts.Children.Add(kopf);
            _scroll.Content = _page; rechts.Children.Add(_scroll);
            Grid.SetColumn(rechts, 1); g.Children.Add(rechts);
            Content = g;
            _table = BuildTable.Load();
            BuildNav();
            Loaded += (s, e) => Refresh();
        }

        string[] PageNames
        {
            get
            {
                return new[] { T("Übersicht", "Overview"), T("Updates & ESU", "Updates & ESU"), T("Härtung", "Hardening"),
                    T("Optionen", "Options"), T("Linux-Probelauf", "Try Linux"), T("Info", "About") };
            }
        }

        /// <summary>Sprachwahl unten in der Seitenleiste: immer sichtbar, die aktive Sprache ist hervorgehoben.</summary>
        void BuildLanguageSwitch()
        {
            // Der Name des Programms ist in beiden Sprachen gleich
            Title = AppName + " " + Program.Version;
            _brand1.Text = "Win10 End-of-Support"; _brand2.Text = "Assistant";
            _brand1.FontSize = _brand2.FontSize = 18;
            _brandSub.Text = T("für PCs mit Windows 10", "for PCs staying on Windows 10");
            _foot.Text = T("Freie Software · MIT-Lizenz", "Free software · MIT licence");
            _lang.Children.Clear();
            _lang.Children.Add(Txt("Language · Sprache", 11, false, B("#9FB3D9"), 0, 5));
            var row = new StackPanel { Orientation = Orientation.Horizontal };
            foreach (var german in new[] { false, true })
            {
                bool active = German == german, target = german;
                var b = new Border { Background = active ? Accent : Brushes.Transparent, BorderBrush = active ? Accent : B("#4A5E8C"), BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(5), Padding = new Thickness(11, 4, 11, 5), Margin = new Thickness(0, 0, 6, 0), Cursor = System.Windows.Input.Cursors.Hand,
                    Child = Txt(german ? "Deutsch" : "English", 13, active, Brushes.White) };
                b.MouseLeftButtonUp += (s, e) => SetLanguage(target);
                row.Children.Add(b);
            }
            _lang.Children.Add(row);
        }

        void SetLanguage(bool german)
        {
            if (German == german) return;
            German = german; Save();
            BuildNav();
            if (_an != null) { _an = Analysis.Run(_an.Sys, _table); ShowPage(); }
        }

        void BuildNav()
        {
            BuildLanguageSwitch();
            _nav.Children.Clear();
            var names = PageNames;
            for (int i = 0; i < names.Length; i++)
            {
                int idx = i;
                var b = new Border { Background = i == _current ? SideSel : Brushes.Transparent, Padding = new Thickness(22, 11, 12, 11), Cursor = System.Windows.Input.Cursors.Hand,
                    BorderBrush = i == _current ? Accent : Brushes.Transparent, BorderThickness = new Thickness(4, 0, 0, 0),
                    Child = Txt(names[i], 15, i == _current, Brushes.White) };
                b.MouseLeftButtonUp += (s, e) => { _current = idx; BuildNav(); ShowPage(); };
                _nav.Children.Add(b);
            }
        }

        async void Refresh(bool online = false)
        {
            if (_busy) return; _busy = true;
            _page.Children.Clear();
            _page.Children.Add(H1(T("Der PC wird geprüft …", "Checking this PC …")));
            _page.Children.Add(Lead(T("Das dauert einige Sekunden. Es wird nichts verändert und nichts gesendet.", "This takes a few seconds. Nothing is changed and nothing is sent.")));
            _page.Children.Add(new ProgressBar { IsIndeterminate = true, Height = 6, Width = 320, HorizontalAlignment = HorizontalAlignment.Left });
            string onlineError = null;
            try
            {
                var table = _table;
                var an = await Task.Run(() =>
                {
                    if (online) try { table = BuildTable.RefreshOnline(); } catch (Exception ex) { onlineError = ex.Message; }
                    return Analysis.Run(SystemInfo.Collect(), table);
                });
                _table = table; _an = an;
            }
            catch (Exception ex) { _page.Children.Add(Txt(ex.ToString(), 12, false, Bad, 12)); _busy = false; return; }
            _busy = false;
            ShowPage();
            if (online) MessageBox.Show(onlineError == null
                ? T("Update-Liste abgeglichen. Stand: ", "Update list refreshed. As of: ") + Date(_table.Stand)
                : T("Der Online-Abgleich ist fehlgeschlagen: ", "Online refresh failed: ") + onlineError, AppName);
        }

        void ShowPage()
        {
            if (_an == null) return;
            _page.Children.Clear(); _scroll.ScrollToTop();
            switch (_current)
            {
                case 0: PageOverview(); break;
                case 1: PageEsu(); break;
                case 2: PageHardening(); break;
                case 3: PageOptions(); break;
                case 4: PageLinux(); break;
                default: PageAbout(); break;
            }
        }
        void Add(params UIElement[] e) { foreach (var x in e) if (x != null) _page.Children.Add(x); }
        void Go(int page) { _current = page; BuildNav(); ShowPage(); }

        // ================================================================ Übersicht
        void PageOverview()
        {
            var s = _an.Sys;
            var hero = new Grid();
            hero.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            hero.ColumnDefinitions.Add(new ColumnDefinition());
            hero.Children.Add(Dot(_an.Overall, 54));
            var ht = Col(Txt(_an.Headline, 26, true, Fg(_an.Overall)), Txt(_an.SubHeadline, 15, false, Ink, 2),
                Txt(s.ProductName + " " + s.DisplayVersion + " · Build " + s.Build + "." + s.Ubr, 13, false, Muted, 8));
            Grid.SetColumn(ht, 1); hero.Children.Add(ht);
            Add(Card(hero, 22, Back(_an.Overall), Fg(_an.Overall)));

            if (s.IsWindows10)
            {
                var tiles = new UniformGrid { Columns = 3, Margin = new Thickness(-5, 0, -5, 0) };
                tiles.Children.Add(Tile(T("Sicherheitsupdates (ESU)", "Security updates (ESU)"), EsuShort(), EsuLevel()));
                tiles.Children.Add(Tile(T("Tage bis ESU-Ende", "Days until ESU ends"), Math.Max(_an.DaysToEsuEnd, 0).ToString(), _an.DaysToEsuEnd > 200 ? Level.Ok : Level.Warn, Date(_table.ConsumerEsuEnd)));
                tiles.Children.Add(Tile(T("Fehlende Patchdays", "Missed Patch Tuesdays"), _an.MissedPatchdays.ToString(), _an.MissedPatchdays == 0 ? Level.Ok : _an.MissedPatchdays == 1 ? Level.Warn : Level.Bad,
                    T("Liste vom ", "list of ") + Date(_table.Latest.Date)));
                Add(tiles);
            }
            Add(H2(T("Was geprüft wurde", "What was checked")));
            foreach (var f in _an.Findings.OrderByDescending(f => f.Level).ThenByDescending(f => f.Key)) Add(FindingCard(f));
            Add(Row(Btn(T("Erneut prüfen", "Check again"), true, () => Refresh()), Btn(T("Update-Liste online abgleichen", "Refresh update list online"), false, () => Refresh(true)),
                Btn(T("Bericht speichern", "Save report"), false, SaveReport)));
            Add(Txt(T("Der Online-Abgleich lädt nur eine kleine Liste der Windows-Updates von GitHub. Über Ihren PC wird dabei nichts übertragen.", "The online refresh only downloads a small list of Windows updates from GitHub. Nothing about your PC is transmitted."), 12, false, Muted, 10));
        }

        Border Tile(string caption, string value, Level l, string sub = null)
        {
            var c = Col(Txt(caption, 13, false, Muted), Txt(value, 24, true, Fg(l), 2), sub == null ? null : Txt(sub, 12, false, Muted));
            var b = Card(c, 16); b.Margin = new Thickness(5, 0, 5, 10); return b;
        }
        string EsuShort()
        {
            switch (_an.Esu)
            {
                case EsuState.Active: case EsuState.ActiveCommercial: return T("angemeldet", "enrolled");
                case EsuState.WarnMsa: return T("Konto prüfen", "check account");
                case EsuState.Expired: return T("abgelaufen", "expired");
                case EsuState.Eligible: return T("nicht angemeldet", "not enrolled");
                case EsuState.Ineligible: return T("nicht berechtigt", "not eligible");
                case EsuState.NotApplicable: return "–";
                default: return T("nicht gefunden", "not found");
            }
        }
        Level EsuLevel()
        {
            return _an.Esu == EsuState.Active || _an.Esu == EsuState.ActiveCommercial ? Level.Ok : _an.Esu == EsuState.WarnMsa ? Level.Warn : _an.Esu == EsuState.NotApplicable ? Level.Info : Level.Bad;
        }

        // ================================================================ Updates & ESU
        void PageEsu()
        {
            var s = _an.Sys; var latest = _table.Latest;
            Add(H1(T("Updates & ESU", "Updates & ESU")),
                Lead(T("ESU steht für „Extended Security Updates“: Sicherheitsupdates, die Microsoft für Windows 10 nach dem Supportende weiter liefert. Für Privatnutzer laufen sie bis ", "ESU means “Extended Security Updates”: security updates Microsoft keeps delivering for Windows 10 after end of support. For consumers they run until ") + Date(_table.ConsumerEsuEnd) + "."));
            foreach (var f in _an.Findings.Where(f => f.Id == "patch" || f.Id == "esu" || f.Id == "cert" || f.Id == "os")) Add(FindingCard(f));

            Add(H2(T("Stand dieses PCs", "This PC's status")));
            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(280) }); grid.ColumnDefinitions.Add(new ColumnDefinition());
            int row = 0;
            Action<string, string> kv = (k, v) =>
            {
                grid.RowDefinitions.Add(new RowDefinition());
                var a = Txt(k, 14, false, Muted, 3, 3); var b = Txt(v, 14, true, null, 3, 3);
                Grid.SetRow(a, row); Grid.SetRow(b, row); Grid.SetColumn(b, 1); grid.Children.Add(a); grid.Children.Add(b); row++;
            };
            kv(T("Installierter Stand", "Installed build"), s.Build + "." + s.Ubr);
            kv(T("Neuester bekannter Stand", "Latest known build"), "19045." + latest.Ubr + " (" + latest.Kb + ", " + Date(latest.Date) + ")");
            kv(T("Letztes installiertes Update", "Last installed update"), s.LastUpdateInstalled == null ? T("unbekannt", "unknown") : Date(s.LastUpdateInstalled.Value));
            kv(T("Anmeldung an Windows", "Windows sign-in"), s.MicrosoftAccountLogon ? T("Microsoft-Konto", "Microsoft account") : T("lokales Konto", "local account"));
            kv(T("ESU-Status dieses Benutzers", "ESU status of this user"), s.EsuEligibility < 0 ? T("kein Eintrag", "no entry") : s.EsuEligibility + " / " + s.EsuResult);
            kv(T("ESU-Status des Geräts", "ESU status of the device"), s.EsuDeviceStatus < 0 ? T("kein Eintrag", "no entry") : s.EsuDeviceStatus.ToString());
            kv(T("ESU-Bausteine in Windows", "ESU components in Windows"), s.EsuComponentsPresent ? T("vorhanden", "present") : T("fehlen", "missing"));
            Add(Card(grid));
            Add(Txt(T("Die Statuswerte stammen aus Windows selbst, Microsoft dokumentiert sie aber nicht. Entscheidend ist deshalb der Vergleich des installierten Stands mit dem neuesten Update.", "The status values come from Windows itself, but Microsoft does not document them. What counts is therefore the comparison of the installed build with the latest update."), 12, false, Muted, 0, 6));
            Add(Row(Btn(T("Windows Update öffnen", "Open Windows Update"), true, () => Open("ms-settings:windowsupdate")),
                Btn(T("ESU-Anmeldung öffnen", "Open ESU enrolment"), false, () => Open("ms-settings:windowsupdate-esu")),
                Btn(T("Status neu bewerten", "Re-evaluate status"), false, Reevaluate),
                Btn(latest.Kb + T(" im Update-Katalog", " in the Update Catalog"), false, () => Open("https://www.catalog.update.microsoft.com/Search.aspx?q=" + latest.Kb))));

            Add(H2(T("So melden Sie den PC an", "How to enrol this PC")));
            Add(Card(Col(
                Txt(T("1. Alle Updates installieren", "1. Install all updates"), 15, true),
                Txt(T("Windows 10 muss Version 22H2 haben und auf dem Stand vom Oktober 2025 oder neuer sein. Erst dann erscheint die Anmeldung.", "Windows 10 must be version 22H2 and at the October 2025 level or newer. Only then does enrolment appear."), 14, false, Muted, 2, 10),
                Txt(T("2. In Windows Update auf „Jetzt registrieren“ klicken", "2. Click “Enroll now” in Windows Update"), 15, true),
                Txt(T("Der Assistent führt durch die Anmeldung. Im Europäischen Wirtschaftsraum (also auch in Deutschland) ist sie mit einem Microsoft-Konto kostenlos.", "The wizard guides you through enrolment. In the European Economic Area it is free with a Microsoft account."), 14, false, Muted, 2, 10),
                Txt(T("3. Danach nach Updates suchen und neu starten", "3. Then check for updates and restart"), 15, true),
                Txt(T("Prüfen Sie anschließend hier, ob der installierte Stand dem neuesten entspricht.", "Afterwards check here whether the installed build matches the latest."), 14, false, Muted, 2))));

            Add(H2(T("ESU mit lokalem Konto", "ESU with a local account")));
            Add(Card(Col(
                Txt(T("Weg A: kostenlos, aber mit Microsoft-Konto", "Option A: free, but with a Microsoft account"), 15, true),
                Txt(T("Sie melden sich mit einem Microsoft-Konto an Windows an. Wichtig: Wer sich länger als 60 Tage nicht mit diesem Konto anmeldet, verliert die Updates und muss sich neu anmelden.", "You sign in to Windows with a Microsoft account. Important: if you do not sign in with that account for more than 60 days, you lose the updates and must enrol again."), 14, false, Muted, 2, 10),
                Txt(T("Weg B: einmalig kaufen (rund 30 €) und beim lokalen Konto bleiben", "Option B: one-time purchase (about €30) and keep the local account"), 15, true),
                Txt(T("Das ist der einzige offizielle Weg, dauerhaft mit lokalem Konto zu arbeiten. Für den Kauf selbst brauchen Sie einmalig ein Microsoft-Konto, danach nicht mehr. Die Lizenz gilt für bis zu zehn PCs.", "This is the only official way to keep working with a local account permanently. You need a Microsoft account once for the purchase, not afterwards. The licence covers up to ten PCs."), 14, false, Muted, 2, 10),
                Txt(T("Weg C: inoffizielles Community-Skript (auf eigenes Risiko)", "Option C: unofficial community script (at your own risk)"), 15, true),
                Txt(T("Das Skript „ConsumerESU“ meldet den PC ohne Microsoft-Konto über die kostenlose Option an. Es umgeht damit eine Bedingung des Angebots. Microsoft hat diesen Weg im Oktober 2025 schon einmal gesperrt und kann das jederzeit wieder tun. Dieses Programm führt das Skript bewusst nicht selbst aus.", "The “ConsumerESU” script enrols the PC without a Microsoft account via the free option. It thereby bypasses a condition of the offer. Microsoft already blocked this route once in October 2025 and may do so again at any time. This program deliberately does not run the script itself."), 14, false, Muted, 2, 4),
                Link("github.com/abbodi1406/ConsumerESU", "https://github.com/abbodi1406/ConsumerESU"))));
            Add(H2(T("Warum erledigt dieses Programm die Anmeldung nicht selbst?", "Why does this program not do the enrolment itself?")));
            Add(Card(Col(
                Txt(T("Das Programm zeigt den Status, öffnet die Anmeldung von Microsoft und erklärt die Wege. Die Anmeldung selbst führt es aus drei Gründen nicht aus:", "The program shows the status, opens Microsoft's enrolment and explains the routes. It does not perform the enrolment itself, for three reasons:"), 14),
                Txt(T("1. Die offizielle Anmeldung braucht Ihr Microsoft-Konto", "1. The official enrolment needs your Microsoft account"), 15, true, null, 10),
                Txt(T("Microsoft bindet die ESU-Lizenz an ein Microsoft-Konto. Konto und Kennwort geben Sie nur in Microsofts eigenem Assistenten ein. Ein fremdes Programm sollte Ihr Kennwort nie verlangen, und dieses tut es nicht.", "Microsoft ties the ESU licence to a Microsoft account. You enter account and password only in Microsoft's own wizard. A third-party program should never ask for your password, and this one does not."), 14, false, Muted, 2),
                Txt(T("2. Der Weg ohne Microsoft-Konto umgeht eine Bedingung von Microsoft", "2. The route without a Microsoft account bypasses a Microsoft condition"), 15, true, null, 10),
                Txt(T("Die kostenlose Anmeldung ganz ohne Konto gibt es nur über ein inoffizielles Skript. Es nutzt Windows-Funktionen, die Microsoft nicht dokumentiert, und Microsoft hat diesen Weg im Oktober 2025 schon einmal gesperrt. Ein Programm, das sich darauf verlässt, kann von heute auf morgen versagen und Sie in falscher Sicherheit wiegen.", "Free enrolment entirely without an account only exists via an unofficial script. It uses Windows functions Microsoft does not document, and Microsoft already blocked this route once in October 2025. A program relying on it can fail overnight and leave you with a false sense of security."), 14, false, Muted, 2),
                Txt(T("3. Das Programm soll vertrauenswürdig und frei verteilbar bleiben", "3. The program should stay trustworthy and freely distributable"), 15, true, null, 10),
                Txt(T("Virenscanner, Windows SmartScreen und die Dienste, die freie Software kostenlos signieren, können Werkzeuge, die Lizenzbedingungen umgehen, anders einstufen als ein Prüfwerkzeug. Ein ähnliches Umgehungswerkzeug für Windows 11 hat Microsoft Defender 2025 als unerwünschtes Programm gemeldet. Deshalb verlinkt das Programm das Skript nur und weist auf das Risiko hin. Dauerhaft mit lokalem Konto zu arbeiten, ist offiziell über den Einmalkauf möglich (Weg B).", "Antivirus programs, Windows SmartScreen and the services that sign free software at no cost may treat tools that bypass licence conditions differently from a diagnostic tool. In 2025 Microsoft Defender flagged a similar bypass tool for Windows 11 as an unwanted program. That is why the program only links the script and points out the risk. Working permanently with a local account is officially possible via the one-time purchase (option B)."), 14, false, Muted, 2))));
            Add(Row(Btn(T("Microsoft: ESU für Windows 10", "Microsoft: ESU for Windows 10"), false, () => Open("https://www.microsoft.com/windows/extended-security-updates"))));
        }

        async void Reevaluate()
        {
            var exe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System), "ClipESUConsumer.exe");
            if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess) exe = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative", "ClipESUConsumer.exe");
            if (!File.Exists(exe)) { MessageBox.Show(T("Die ESU-Bausteine fehlen auf diesem PC. Installieren Sie zuerst alle Updates.", "The ESU components are missing on this PC. Install all updates first."), AppName); return; }
            await Task.Run(() =>
            {
                try { using (var p = Process.Start(new ProcessStartInfo(exe, "-evaluateEligibility") { UseShellExecute = false, CreateNoWindow = true })) p.WaitForExit(30000); } catch { }
            });
            Refresh();
        }

        // ================================================================ Härtung
        void PageHardening()
        {
            var s = _an.Sys;
            Add(H1(T("Härtung", "Hardening")),
                Lead(T("Hier schalten Sie Werbung und Upgrade-Hinweise ab und schließen bekannte Angriffswege. Jede Änderung wird vorher gesichert und lässt sich einzeln zurücknehmen. Nichts wird gelöscht.", "Here you switch off ads and upgrade prompts and close known attack paths. Every change is backed up first and can be undone individually. Nothing is deleted.")));
            Add(Card(Txt(T("Ehrlich gesagt: Gegen die Vollbild-Werbung für neue PCs bietet Microsoft keinen Schalter an. Die optionale Einstellung „Kampagnen-Einblendungen von Windows Update abschalten“ schaltet den Baustein ab, über den Windows solche Hinweise einblendet; dass damit jede Werbung verschwindet, ist nicht nachgewiesen. Und Härtung ersetzt keine Sicherheitsupdates – melden Sie den PC zuerst für ESU an.", "To be honest: Microsoft offers no switch against the full-screen ads for new PCs. The optional setting “Turn off Windows Update campaign pop-ups” switches off the component Windows uses for such notices; it is not proven that this removes every ad. And hardening does not replace security updates – enrol the PC in ESU first."), 14, false, Ink), 14, InfoBg, Info));
            _checks.Clear();
            var cat = Tweaks.Catalog();
            var names = new Dictionary<TweakCategory, string> {
                { TweakCategory.Security, T("Sicherheit", "Security") }, { TweakCategory.Upgrade, T("Upgrade-Hinweise", "Upgrade prompts") },
                { TweakCategory.Ads, T("Werbung und Vorschläge", "Ads and suggestions") }, { TweakCategory.Privacy, T("Datenschutz", "Privacy") } };
            foreach (var c in names.Keys)
            {
                Add(H2(names[c]));
                foreach (var t in cat.Where(x => x.Category == c)) Add(TweakCard(t, Tweaks.IsApplied(t, s)));
            }
            _restorePoint = new CheckBox { Content = T("Vorher einen Windows-Wiederherstellungspunkt anlegen (empfohlen)", "Create a Windows restore point first (recommended)"), IsChecked = true, FontSize = 14, Margin = new Thickness(0, 14, 0, 0) };
            Add(_restorePoint);
            Add(Row(Btn(T("Ausgewählte Einstellungen anwenden", "Apply selected settings"), true, ApplySelected),
                Btn(T("Empfohlene auswählen", "Select recommended"), false, () => { foreach (var kv in _checks) kv.Value.IsChecked = cat.First(t => t.Id == kv.Key).Recommended; }),
                Btn(T("Auswahl aufheben", "Clear selection"), false, () => { foreach (var kv in _checks) kv.Value.IsChecked = false; })));
            Add(Txt(T("Einstellungen mit dem Schild-Hinweis ändern Systemwerte und brauchen Administratorrechte. Windows fragt dann einmal nach.", "Settings marked “system” change system values and need administrator rights. Windows will ask once."), 12, false, Muted, 10));
        }

        Border TweakCard(Tweak t, bool? applied)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var cb = new CheckBox { VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 3, 12, 0), IsChecked = applied == false && t.Recommended, IsEnabled = applied == false };
            if (applied == false) _checks[t.Id] = cb;
            g.Children.Add(cb);
            var head = new WrapPanel();
            head.Children.Add(Txt(t.Title, 15, true));
            var body = Col(head, Txt(t.Description, 14, false, Muted, 3));
            if (!string.IsNullOrEmpty(t.RiskNote)) body.Children.Add(Txt("⚠ " + t.RiskNote, 13, false, Warn, 4));
            var exp = new Expander { Header = T("Was wird geändert?", "What is changed?"), FontSize = 12, Foreground = Muted, Margin = new Thickness(0, 6, 0, 0) };
            exp.Content = new TextBox { Text = t.Equivalent, IsReadOnly = true, BorderThickness = new Thickness(0), Background = Bg, FontFamily = new FontFamily("Consolas"), FontSize = 12, TextWrapping = TextWrapping.Wrap, Padding = new Thickness(8), Margin = new Thickness(0, 4, 0, 0) };
            body.Children.Add(exp);
            Grid.SetColumn(body, 1); g.Children.Add(body);
            var right = new StackPanel { Margin = new Thickness(12, 0, 0, 0), MinWidth = 120 };
            right.Children.Add(applied == true ? Pill(T("aktiv", "active"), Ok, OkBg) : applied == false ? Pill(T("nicht aktiv", "not active"), Muted, Bg) : Pill(T("hier nicht möglich", "not available here"), Muted, Bg));
            if (!t.Recommended) right.Children.Add(new Border { Margin = new Thickness(0, 5, 0, 0), Child = Pill(T("optional", "optional"), Warn, WarnBg) });
            if (t.Machine) right.Children.Add(new Border { Margin = new Thickness(0, 5, 0, 0), Child = Pill(T("🛡 System", "🛡 system"), Info, InfoBg) });
            if (applied == true && Tweaks.HasBackup(t)) right.Children.Add(Link(T("Zurücknehmen", "Undo"), "", 8).WithClick(() => RunTweaks(new string[0], new[] { t.Id }, false)));
            Grid.SetColumn(right, 2); g.Children.Add(right);
            return Card(g, 14);
        }

        void ApplySelected()
        {
            var ids = _checks.Where(kv => kv.Value.IsChecked == true).Select(kv => kv.Key).ToArray();
            if (ids.Length == 0) { MessageBox.Show(T("Es ist nichts ausgewählt.", "Nothing is selected."), AppName); return; }
            var cat = Tweaks.Catalog().Where(t => ids.Contains(t.Id)).ToList();
            var msg = T("Diese Einstellungen werden jetzt gesetzt:\n\n", "These settings will now be applied:\n\n") + string.Join("\n", cat.Select(t => "• " + t.Title)) +
                T("\n\nDer bisherige Zustand wird gesichert. Sie können jede Einstellung später zurücknehmen. Fortfahren?", "\n\nThe previous state is backed up. You can undo each setting later. Continue?");
            if (MessageBox.Show(msg, AppName, MessageBoxButton.OKCancel, MessageBoxImage.Question) != MessageBoxResult.OK) return;
            RunTweaks(ids, new string[0], _restorePoint != null && _restorePoint.IsChecked == true);
        }

        async void RunTweaks(string[] apply, string[] undo, bool restorePoint)
        {
            if (_busy) return;
            var cat = Tweaks.Catalog().ToDictionary(t => t.Id);
            Func<string[], bool, string[]> pick = (ids, machine) => ids.Where(id => cat[id].Machine == machine).ToArray();
            var results = new List<TweakResult>();
            Cursor = System.Windows.Input.Cursors.Wait;
            try
            {
                await Task.Run(() =>
                {
                    results.AddRange(Program.RunTweaks(pick(apply, false), pick(undo, false), false, false));
                    var ma = pick(apply, true); var mu = pick(undo, true);
                    if (ma.Length + mu.Length > 0)
                        results.AddRange(_an.Sys.IsElevated ? Program.RunTweaks(ma, mu, restorePoint, true) : Program.RunElevated(ma, mu, restorePoint));
                });
            }
            finally { Cursor = null; }
            var failed = results.Where(r => !r.Ok && r.Id != "restorepoint").ToList();
            bool restart = results.Any(r => r.Ok && cat.ContainsKey(r.Id) && cat[r.Id].NeedsRestart);
            var text = failed.Count == 0
                ? T("Erledigt. Alle Änderungen wurden übernommen.", "Done. All changes were applied.")
                : T("Nicht alles hat geklappt:\n\n", "Not everything worked:\n\n") + string.Join("\n", failed.Select(r => "• " + (cat.ContainsKey(r.Id) ? cat[r.Id].Title : r.Id) + ": " + r.Message));
            var rp = results.FirstOrDefault(r => r.Id == "restorepoint" && !r.Ok);
            if (rp != null) text += "\n\n" + rp.Message;
            if (restart) text += T("\n\nBitte starten Sie den PC neu, damit die Änderung wirksam wird.", "\n\nPlease restart the PC for the change to take effect.");
            MessageBox.Show(text, AppName, MessageBoxButton.OK, failed.Count == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
            Refresh();
        }

        // ================================================================ Optionen
        void PageOptions()
        {
            var s = _an.Sys;
            Add(H1(T("Optionen im Vergleich", "Options compared")),
                Lead(T("Was tun mit einem PC, der kein Windows 11 bekommt? Hier stehen alle Wege mit Kosten, Schutzdauer und Haken – ohne Werbung für einen davon.", "What to do with a PC that does not get Windows 11? Here are all routes with cost, protection period and catches – without advertising any of them.")));

            string rec = _an.Esu == EsuState.Active || _an.Esu == EsuState.ActiveCommercial
                ? T("Sie sind bis ", "You are covered until ") + Date(_table.ConsumerEsuEnd) + T(" versorgt. Nutzen Sie die Zeit, um in Ruhe zu entscheiden, wie es danach weitergeht: Linux ausprobieren, 0patch einplanen oder einen neueren PC anschaffen.", ". Use the time to decide calmly how to continue afterwards: try Linux, plan for 0patch or get a newer PC.")
                : T("Melden Sie den PC zuerst für ESU an. Das ist im EWR kostenlos, dauert wenige Minuten und verschafft Zeit bis ", "Enrol the PC in ESU first. In the EEA it is free, takes a few minutes and buys time until ") + Date(_table.ConsumerEsuEnd) + T(". Alles andere können Sie danach in Ruhe entscheiden.", ". Everything else can be decided calmly afterwards.");
            Add(Card(Col(Txt(T("Empfehlung für diesen PC", "Recommendation for this PC"), 16, true), Txt(rec, 14, false, Ink, 4)), 18, OkBg, Ok));

            Add(H2(T("Kann dieser PC Windows 11?", "Can this PC run Windows 11?")));
            var l = _an.Win11 == 2 ? Level.Ok : _an.Win11 == 1 ? Level.Warn : Level.Bad;
            var title = _an.Win11 == 2 ? T("Voraussichtlich ja – offiziell geeignet", "Probably yes – officially suitable")
                : _an.Win11 == 1 ? T("Nicht offiziell, aber technisch möglich", "Not officially, but technically possible") : T("Nein, technisch nicht möglich", "No, technically impossible");
            var w = Col(Txt(title, 15, true, Fg(l)));
            foreach (var r in _an.Win11Reasons) w.Children.Add(Txt("• " + r, 14, false, Muted, 3));
            w.Children.Add(Txt("CPU: " + s.CpuName + " · RAM: " + Math.Round(s.RamGb) + " GB · UEFI: " + YesNo(s.IsUefi) + " · Secure Boot: " + (s.SecureBootEnabled == null ? "?" : YesNo(s.SecureBootEnabled.Value)) +
                " · TPM: " + (s.TpmState == 2 ? "2.0" : s.TpmState == 1 ? "1.2" : s.TpmState == 0 ? T("keins", "none") : T("vorhanden/unbekannt", "present/unknown")), 12, false, Muted, 8));
            if (_an.Win11 == 2) w.Children.Add(Txt(T("Prüfen Sie in Windows Update, ob das Upgrade angeboten wird. TPM und Secure Boot lassen sich oft in der Firmware (BIOS) einschalten.", "Check in Windows Update whether the upgrade is offered. TPM and Secure Boot can often be enabled in the firmware (BIOS)."), 14, false, Ink, 6));
            Add(Card(w));

            Add(H2(T("Die Wege im Überblick", "The routes at a glance")));
            Option(T("ESU – verlängerte Sicherheitsupdates", "ESU – Extended Security Updates"), T("Empfohlen bis Oktober 2027", "Recommended until October 2027"), Level.Ok,
                T("im EWR 0 € mit Microsoft-Konto, sonst rund 30 € einmalig", "€0 in the EEA with a Microsoft account, otherwise about €30 once"), Date(_table.ConsumerEsuEnd),
                T("Offizielles Angebot von Microsoft. Vollständige Sicherheitsupdates wie bisher.", "Official Microsoft offer. Full security updates as before."),
                T("Bindung an ein Microsoft-Konto. Endet in absehbarer Zeit; ob Microsoft noch einmal verlängert, ist offen.", "Tied to a Microsoft account. Ends in the foreseeable future; whether Microsoft extends again is open."), null);
            Option("0patch", T("Für die Zeit nach ESU", "For the time after ESU"), Level.Info,
                T("24,95 € netto pro PC und Jahr (Pro)", "€24.95 net per PC and year (Pro)"), T("mindestens Oktober 2030", "at least October 2030"),
                T("Kleine Korrekturen für kritische Lücken, direkt im Arbeitsspeicher. Kein Neustart, wenig Aufwand.", "Small fixes for critical vulnerabilities, applied in memory. No restart, little effort."),
                T("Deckt nur kritische Lücken ab, nicht alle. Die Gratis-Stufe enthält nur einzelne Patches und ist kein Ersatz für Sicherheitsupdates. Kleiner Anbieter.", "Covers only critical vulnerabilities, not all. The free tier contains only selected patches and is no replacement for security updates. Small vendor."), "https://0patch.com/pricing.html");
            Option("Linux", T("Kostenlos und langfristig", "Free and long-term"), Level.Ok,
                "0 €", T("Linux Mint 22.x bis April 2029, danach Upgrade", "Linux Mint 22.x until April 2029, then upgrade"),
                T("Läuft auf alter Hardware flott und bekommt viele Jahre Updates. Für Surfen, E-Mail, Office und Fotos völlig ausreichend.", "Runs well on old hardware and gets updates for many years. Perfectly sufficient for browsing, email, office work and photos."),
                T("Umgewöhnung. Microsoft Office, Adobe-Programme und viele Online-Spiele mit Kopierschutz laufen nicht. Vor dem Umstieg unbedingt Daten sichern.", "Takes getting used to. Microsoft Office, Adobe programs and many online games with anti-cheat do not run. Back up your data before switching."), null, () => Go(4), T("Linux-Probelauf ansehen", "See Try Linux"));
            Option(T("Windows 11 trotz fehlender Freigabe", "Windows 11 on unsupported hardware"), T("Nur für Versierte", "For experienced users only"), Level.Warn,
                "0 €", T("unbestimmt", "undetermined"),
                T("Mit Werkzeugen wie Rufus lässt sich Windows 11 oft trotzdem installieren.", "With tools like Rufus, Windows 11 can often be installed anyway."),
                T("Microsoft sichert solchen PCs keine Updates zu. Auf Prozessoren ohne SSE4.2 startet Windows 11 gar nicht. Stiftung Warentest rät ab.", "Microsoft does not guarantee updates for such PCs. On CPUs without SSE4.2 Windows 11 does not boot at all."), null);
            Option(T("Windows 10 LTSC", "Windows 10 LTSC"), T("Für Privatleute problematisch", "Problematic for private users"), Level.Bad,
                T("nur über Firmenlizenzen", "only via business licences"), T("je nach Ausgabe 2029 oder 2032", "2029 or 2032 depending on edition"),
                T("Technisch ein Windows 10 mit langem Support.", "Technically a Windows 10 with long support."),
                T("Microsoft verkauft LTSC nicht an Privatleute. Die IoT-Ausgabe darf laut Lizenz nicht als normaler Alltags-PC genutzt werden. Günstige Schlüssel aus dem Netz sind ein Risiko.", "Microsoft does not sell LTSC to private users. Under its licence the IoT edition must not be used as a general-purpose PC. Cheap keys from the web are a risk."), null);
            Option(T("Neuer oder gebrauchter PC", "New or refurbished PC"), T("Wenn Windows-Programme nötig sind", "If Windows programs are needed"), Level.Info,
                T("gebraucht etwa 150–350 €, neu ab etwa 500 €", "refurbished about €150–350, new from about €500"), T("viele Jahre", "many years"),
                T("Generalüberholte Büro-Notebooks mit Windows 11 sind günstig und schonen Ressourcen.", "Refurbished business laptops with Windows 11 are affordable and save resources."),
                T("Kosten und Umzug der Daten. Bei Desktop-PCs reicht manchmal ein neuer Prozessor.", "Cost and moving your data. For desktop PCs a new CPU is sometimes enough."), null);
            Option(T("Ohne Updates weitermachen", "Carry on without updates"), T("Nicht empfohlen", "Not recommended"), Level.Bad,
                "0 €", T("kein Schutz", "no protection"),
                T("Kein Aufwand. Browser, Defender-Signaturen und Microsoft 365 werden noch bis 2028 aktualisiert.", "No effort. Browsers, Defender definitions and Microsoft 365 are still updated until 2028."),
                T("Jeden Monat bleiben Hunderte Sicherheitslücken in Windows offen. Ab ", "Every month hundreds of vulnerabilities in Windows stay open. From ") + Date(_table.WuCertDeadline) + T(" funktioniert Windows Update auf solchen PCs gar nicht mehr. Nur für Rechner ohne Internet vertretbar.", " Windows Update stops working on such PCs altogether. Only acceptable for PCs without internet."), null);
            Add(Txt(T("Stand der Angaben: Dezember 2026. Preise und Fristen können sich ändern. Keine Rechtsberatung.", "Information as of December 2026. Prices and deadlines may change. Not legal advice."), 12, false, Muted, 6));
        }

        static string YesNo(bool b) { return b ? T("ja", "yes") : T("nein", "no"); }

        void Option(string name, string verdict, Level l, string cost, string until, string pro, string con, string link, Action action = null, string actionLabel = null)
        {
            var head = new DockPanel();
            var pill = Pill(verdict, Fg(l), Back(l)); DockPanel.SetDock(pill, Dock.Right); head.Children.Add(pill);
            head.Children.Add(Txt(name, 16, true));
            var c = Col(head, Txt(T("Kosten: ", "Cost: ") + cost + "   ·   " + T("Schutz bis: ", "Protected until: ") + until, 13, false, Muted, 4, 6),
                Txt("＋ " + pro, 14, false, Ink, 2), Txt("－ " + con, 14, false, Ink, 4));
            if (link != null) c.Children.Add(Link(link.Replace("https://", ""), link, 6));
            if (action != null) c.Children.Add(Row(Btn(actionLabel, false, action)));
            Add(Card(c));
        }

        // ================================================================ Linux
        void PageLinux()
        {
            Add(H1(T("Linux-Probelauf", "Try Linux")),
                Lead(T("Linux lässt sich vom USB-Stick starten und ausprobieren, ohne dass sich an Windows etwas ändert. So sehen Sie gefahrlos, ob Ihr PC und Ihre Geräte damit funktionieren.", "Linux can be started from a USB stick and tried out without changing anything in Windows. This way you can safely see whether your PC and devices work with it.")));
            Step("1", T("Daten sichern", "Back up your data"), T("Kopieren Sie Ihre Dokumente, Fotos und Browser-Lesezeichen auf eine externe Festplatte. Für den Probelauf ist das nicht nötig, vor einer Installation aber Pflicht.", "Copy your documents, photos and browser bookmarks to an external drive. Not needed for the trial run, but mandatory before installing."), null, null);
            Step("2", T("Linux Mint herunterladen", "Download Linux Mint"), T("Linux Mint sieht Windows ähnlich und gilt als einsteigerfreundlich. Laden Sie die „Cinnamon Edition“ nur von der offiziellen Seite.", "Linux Mint looks similar to Windows and is considered beginner-friendly. Download the “Cinnamon Edition” from the official site only."), "linuxmint.com/download.php", "https://linuxmint.com/download.php");
            Step("3", T("USB-Stick erstellen", "Create the USB stick"), T("Sie brauchen einen leeren Stick mit mindestens 8 GB. Achtung: Der Stick wird dabei vollständig gelöscht. Das freie Programm Rufus schreibt die heruntergeladene Datei auf den Stick.", "You need an empty stick with at least 8 GB. Caution: the stick is erased completely. The free program Rufus writes the downloaded file to the stick."), "rufus.ie", "https://rufus.ie/");
            Step("4", T("Vom Stick starten", "Boot from the stick"), T("Starten Sie den PC neu und drücken Sie direkt nach dem Einschalten die Taste für das Startmenü (je nach Hersteller F12, F11, F9, F8 oder Esc). Wählen Sie den USB-Stick und dann „Start Linux Mint“.", "Restart the PC and press the boot-menu key right after power-on (F12, F11, F9, F8 or Esc depending on the vendor). Choose the USB stick, then “Start Linux Mint”."), null, null);
            Step("5", T("In Ruhe ausprobieren", "Try it out calmly"), T("Prüfen Sie WLAN, Ton, Drucker, Webcam und Ihre wichtigsten Webseiten. Solange Sie nicht auf „Install Linux Mint“ klicken, bleibt Windows unverändert. Nach dem Neustart ohne Stick ist alles wie vorher.", "Check Wi-Fi, sound, printer, webcam and your most important websites. As long as you do not click “Install Linux Mint”, Windows stays unchanged. After restarting without the stick everything is as before."), null, null);
            Add(H2(T("Hilfe vor Ort", "Help near you")));
            Add(Card(Col(Txt(T("Die Initiative „End of 10“ vermittelt Repair-Cafés und Vereine, die beim Umstieg persönlich helfen – auch in Deutschland.", "The “End of 10” initiative lists repair cafés and groups that help in person with the switch."), 14),
                Link("endof10.org", "https://endof10.org/", 6))));
            Add(H2(T("Was unter Linux nicht geht", "What does not work on Linux")));
            Add(Card(Col(Txt(T("• Microsoft Office und Adobe-Programme (Alternativen: LibreOffice, GIMP, die Web-Versionen)", "• Microsoft Office and Adobe programs (alternatives: LibreOffice, GIMP, the web versions)"), 14),
                Txt(T("• Viele Online-Spiele mit Kopierschutz gegen Schummeln", "• Many online games with anti-cheat"), 14, false, null, 3),
                Txt(T("• Einzelne Drucker, Scanner und Spezialgeräte, für die es nur Windows-Treiber gibt", "• Some printers, scanners and special devices with Windows-only drivers"), 14, false, null, 3),
                Txt(T("Wenn BitLocker (Geräteverschlüsselung) aktiv ist, halten Sie vor Änderungen am Startvorgang den Wiederherstellungsschlüssel bereit.", "If BitLocker (device encryption) is active, keep the recovery key at hand before changing anything about booting."), 13, false, Warn, 8))));
        }

        void Step(string no, string title, string text, string linkText, string link)
        {
            var g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto }); g.ColumnDefinitions.Add(new ColumnDefinition());
            g.Children.Add(new Border { Width = 32, Height = 32, CornerRadius = new CornerRadius(16), Background = Accent, Margin = new Thickness(0, 0, 14, 0), VerticalAlignment = VerticalAlignment.Top,
                Child = new TextBlock { Text = no, Foreground = Brushes.White, FontWeight = FontWeights.Bold, FontSize = 15, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } });
            var c = Col(Txt(title, 15, true), Txt(text, 14, false, Muted, 3));
            if (link != null) c.Children.Add(Link(linkText, link, 6));
            Grid.SetColumn(c, 1); g.Children.Add(c);
            Add(Card(g, 16));
        }

        // ================================================================ Info
        void PageAbout()
        {
            Add(H1(T("Über dieses Programm", "About this program")),
                Lead(T("Win10 End-of-Support Assistant ist freie Software unter der MIT-Lizenz. Er kostet nichts, enthält keine Werbung und sendet keine Daten.", "Win10 End-of-Support Assistant is free software under the MIT licence. It costs nothing, contains no ads and sends no data.")));
            Add(Card(Col(
                Txt(T("Was das Programm tut – und was nicht", "What the program does – and what it does not"), 16, true),
                Txt(T("• Es liest den Zustand des PCs aus. Dafür braucht es keine Administratorrechte.", "• It reads the state of the PC. This needs no administrator rights."), 14, false, null, 6),
                Txt(T("• Es ändert nur, was Sie auf der Seite „Härtung“ auswählen und bestätigen.", "• It only changes what you select and confirm on the “Hardening” page."), 14, false, null, 3),
                Txt(T("• Es lädt nichts nach und führt keinen Code aus dem Internet aus.", "• It downloads nothing and runs no code from the internet."), 14, false, null, 3),
                Txt(T("• Es deinstalliert nichts und schaltet keine Schutzfunktionen ab.", "• It uninstalls nothing and does not switch off protections."), 14, false, null, 3),
                Txt(T("• Es ist kein Produkt von Microsoft und steht in keiner Verbindung zu Microsoft. Windows ist eine Marke der Microsoft-Unternehmensgruppe.", "• It is not a Microsoft product and is not affiliated with Microsoft. Windows is a trademark of the Microsoft group of companies."), 14, false, null, 3))));
            Add(Card(Col(
                Txt(T("Sicherung der Änderungen", "Backup of changes"), 16, true),
                Txt(T("Der Zustand vor jeder Änderung liegt in diesen Dateien:", "The state before each change is stored in these files:"), 14, false, Muted, 4),
                Txt(Tweaks.BackupLocation(false), 12, false, Ink, 4), Txt(Tweaks.BackupLocation(true), 12, false, Ink, 2))));
            Add(Card(Col(
                Txt(T("Quelltext, Fehler melden, mitmachen", "Source code, report issues, contribute"), 16, true),
                Link(Program.Repo.Replace("https://", ""), Program.Repo, 6),
                Txt(T("Version ", "Version ") + Program.Version + T(" · Update-Liste vom ", " · update list of ") + Date(_table.Stand), 13, false, Muted, 8))));
            Add(Row(Btn(T("Bericht speichern", "Save report"), false, SaveReport)));
            Add(Txt(T("Die Sprache wählen Sie unten links. Das Programm merkt sich die Wahl.", "Choose the language at the bottom left. The program remembers your choice."), 12, false, Muted, 10));
        }

        void SaveReport()
        {
            var dlg = new Microsoft.Win32.SaveFileDialog { FileName = "Win10-End-of-Support-Assistant-" + T("Bericht", "report") + "-" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt", Filter = "Text (*.txt)|*.txt" };
            if (dlg.ShowDialog(this) == true) File.WriteAllText(dlg.FileName, Program.CheckText(_an), System.Text.Encoding.UTF8);
        }
    }

    static class Ext
    {
        /// <summary>Macht aus einem Link-Text eine Aktion statt eines Seitenaufrufs.</summary>
        public static TextBlock WithClick(this TextBlock tb, Action a)
        {
            var h = new System.Windows.Documents.Hyperlink(new System.Windows.Documents.Run(((System.Windows.Documents.Run)((System.Windows.Documents.Hyperlink)tb.Inlines.FirstInline).Inlines.FirstInline).Text)) { Foreground = Accent };
            h.Click += (s, e) => a();
            return new TextBlock(h) { FontSize = 14, Margin = tb.Margin };
        }
    }
}
