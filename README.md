# Win10 End-of-Support Assistant

**A free tool for PCs running Windows 10 after end of support.** It shows whether the PC still receives security updates, explains Extended Security Updates (ESU), lists the residual risks, reversibly switches off ads and upgrade prompts, and compares the ways out honestly.

Licence: MIT · free of charge, no ads, no data transmission · user interface in English and German

[Deutsche Beschreibung weiter unten](#deutsch)

> Not a Microsoft product and not affiliated with Microsoft. Windows is a trademark of the Microsoft group of companies.

![Overview](docs/images/overview.png)

## What it does

| Page | Content |
|---|---|
| **Overview** | A traffic light for the whole PC: patch level, ESU enrolment, antivirus, deadlines. Every finding is explained in one sentence, with a button that opens the matching Windows setting. |
| **Updates & ESU** | Compares the installed build with the latest update for Windows 10 22H2 instead of trusting the Windows message. Shows the ESU status, leads to enrolment and explains the three routes with a local account. |
| **Hardening** | 21 reversible settings: arm Defender protections, remove legacy protocols, switch off ads, tips and upgrade prompts. Every change is backed up first and can be undone individually. |
| **Options** | ESU, 0patch, Linux, Windows 11 on unsupported hardware, LTSC, a new PC, no updates: cost, protection period, catches. Includes a check whether the PC could run Windows 11. |
| **Try Linux** | Step-by-step guide for a risk-free trial from a USB stick. |

| ![Updates & ESU](docs/images/updates.png) | ![Hardening](docs/images/hardening.png) |
|---|---|

## Principles

- **Reads without administrator rights.** Windows only asks once, and only when you want to change system settings.
- **Nothing without confirmation.** Every change is shown and backed up first.
- **Only reversible changes.** The program uninstalls nothing and switches off no protection.
- **No downloads of code.** It runs no code from the internet. The optional online refresh only loads the list of Windows updates (`data/builds.json`) from this repository.
- **Honest.** What does not work on Home or Pro is not offered. Microsoft offers no switch against full-screen ads for new PCs; the program has an optional setting that turns off the component behind such pop-ups and says clearly that its effect on every ad is not proven.

## Install

1. Download `Win10EndOfSupportAssistant.exe` from [Releases](../../releases).
2. Run it. No installation and no extra software are needed: the program uses .NET Framework 4.8, which ships with Windows 10.

The program starts in English. Choose **English** or **Deutsch** at the bottom left; the choice is remembered.

Early versions are not code-signed yet, so Windows SmartScreen warns on first start ("More info" → "Run anyway"). Verify the SHA-256 checksum from the release first.

## Command line

```
Win10EndOfSupportAssistant.exe --check [--json] [--online]      check the PC (exit code 0 fine, 1 warnings, 2 action needed)
Win10EndOfSupportAssistant.exe --list                           all settings and their state
Win10EndOfSupportAssistant.exe --apply pua,asr --restore-point  apply settings (system settings need administrator rights)
Win10EndOfSupportAssistant.exe --undo pua                       undo a setting
Win10EndOfSupportAssistant.exe --out report.txt --lang de       write output to a file; language en (default) or de
```

## ESU with a local account

Officially and permanently this only works via the one-time purchase (about €30), which needs a Microsoft account once. The free route without a Microsoft account exists only as an unofficial script ([abbodi1406/ConsumerESU](https://github.com/abbodi1406/ConsumerESU)). This program explains all routes but deliberately does not run that script itself, because it bypasses a condition of the offer and Microsoft has already blocked the route once. The reasons are explained in the program on the "Updates & ESU" page.

## Tested

See the [test report](docs/TESTS.md) for what was tested, what was found and what has not been tested yet.

## Documentation

The full project documentation is available as a PDF: [docs/Documentation.pdf](docs/Documentation.pdf) (English) and [docs/Dokumentation.pdf](docs/Dokumentation.pdf) (German). It contains the research behind the program, every hint of the program explained with links, a glossary, the tests and all commands.

## Build

```
dotnet build src/Win10EndOfSupportAssistant -c Release
```

The project targets .NET Framework 4.8 (WPF). It also builds on Linux with the .NET SDK (`EnableWindowsTargeting`). Official releases are built by GitHub Actions on Windows. `python3 tools/update_builds.py` refreshes the list of Windows updates.

## All settings in detail

Every setting with registry paths, effect and how it is undone: [docs/SETTINGS.md](docs/SETTINGS.md).

## Contributing

Bug reports and improvements are welcome, especially test results from Windows 10 Home and from PCs with and without ESU enrolment. Microsoft does not document the ESU status values; feedback on them helps everyone.

---

<a name="deutsch"></a>

# Deutsch

**Freies Werkzeug für PCs mit Windows 10 nach dem Supportende.** Es zeigt, ob der PC noch Sicherheitsupdates erhält, erklärt die verlängerten Sicherheitsupdates (ESU), nennt die Restrisiken, schaltet Werbung und Upgrade-Hinweise umkehrbar ab und vergleicht die Auswege ehrlich.

Lizenz: MIT · kostenlos, ohne Werbung, ohne Datenübertragung · Oberfläche auf Englisch und Deutsch

> Kein Produkt von Microsoft und nicht mit Microsoft verbunden. Windows ist eine Marke der Microsoft-Unternehmensgruppe.

## Was es kann

| Seite | Inhalt |
|---|---|
| **Übersicht** | Ampel für den ganzen PC: Update-Stand, ESU-Anmeldung, Virenschutz, Fristen. Jeder Punkt in einem Satz erklärt, mit Schaltfläche zur passenden Windows-Einstellung. |
| **Updates & ESU** | Vergleicht den installierten Stand mit dem neuesten Update für Windows 10 22H2, statt der Windows-Meldung zu glauben. Zeigt den ESU-Status, führt zur Anmeldung und erklärt die drei Wege mit lokalem Konto. |
| **Härtung** | 21 umkehrbare Einstellungen: Defender-Schutz scharf schalten, veraltete Protokolle entfernen, Werbung, Tipps und Upgrade-Hinweise abschalten. Jede Änderung wird vorher gesichert und lässt sich einzeln zurücknehmen. |
| **Optionen** | ESU, 0patch, Linux, Windows 11 trotz fehlender Freigabe, LTSC, neuer PC, ohne Updates: Kosten, Schutzdauer, Haken. Dazu die Prüfung, ob der PC Windows 11 könnte. |
| **Linux-Probelauf** | Schritt-für-Schritt-Anleitung für einen gefahrlosen Test vom USB-Stick. |

## Grundsätze

- **Lesen ohne Administratorrechte.** Erst wenn Sie Systemeinstellungen ändern wollen, fragt Windows einmal nach.
- **Nichts ohne Rückfrage.** Jede Änderung wird vorher angezeigt und gesichert.
- **Nur Umkehrbares.** Das Programm deinstalliert nichts und schaltet keine Schutzfunktionen ab.
- **Kein Nachladen.** Es führt keinen Code aus dem Internet aus. Der optionale Online-Abgleich lädt nur die Liste der Windows-Updates (`data/builds.json`) aus diesem Repository.
- **Ehrlich.** Was auf Home oder Pro nicht wirkt, wird nicht angeboten. Gegen Vollbild-Werbung für neue PCs bietet Microsoft keinen Schalter an; das Programm hat eine optionale Einstellung, die den Baustein hinter solchen Einblendungen abschaltet, und sagt offen, dass ihre Wirkung auf jede Werbung nicht nachgewiesen ist.

## Installation

1. Unter [Releases](../../releases) die Datei `Win10EndOfSupportAssistant.exe` herunterladen.
2. Starten. Eine Installation ist nicht nötig, das Programm läuft auf jedem Windows 10 ohne Zusatzsoftware (.NET Framework 4.8 ist vorinstalliert).

Das Programm startet auf Englisch. Unten links wählen Sie **English** oder **Deutsch**; die Wahl wird gemerkt.

Die ersten Versionen sind noch nicht digital signiert. Windows SmartScreen zeigt deshalb beim ersten Start eine Warnung („Weitere Informationen“ → „Trotzdem ausführen“). Prüfen Sie vorher die SHA-256-Prüfsumme aus dem Release.

## Befehlszeile

```
Win10EndOfSupportAssistant.exe --check [--json] [--online]      PC prüfen (Rückgabewert 0 in Ordnung, 1 Hinweise, 2 Handlungsbedarf)
Win10EndOfSupportAssistant.exe --list                           alle Einstellungen mit Zustand
Win10EndOfSupportAssistant.exe --apply pua,asr --restore-point  Einstellungen setzen (Systemeinstellungen brauchen Administratorrechte)
Win10EndOfSupportAssistant.exe --undo pua                       Einstellung zurücknehmen
Win10EndOfSupportAssistant.exe --out bericht.txt --lang de      Ausgabe in Datei; Sprache en (Voreinstellung) oder de
```

## ESU mit lokalem Konto

Offiziell und dauerhaft geht das nur über den Einmalkauf (rund 30 €), für den einmalig ein Microsoft-Konto nötig ist. Den kostenlosen Weg ohne Microsoft-Konto gibt es nur als inoffizielles Skript ([abbodi1406/ConsumerESU](https://github.com/abbodi1406/ConsumerESU)). Dieses Programm erklärt alle Wege, führt das Skript aber bewusst nicht selbst aus, weil es eine Bedingung des Angebots umgeht und Microsoft den Weg schon einmal gesperrt hat. Die Gründe stehen im Programm auf der Seite „Updates & ESU“.

## Getestet

Was getestet wurde, was dabei gefunden wurde und was noch nicht getestet ist, steht im [Testprotokoll](docs/TESTS.md#deutsch).

## Dokumentation

Die vollständige Dokumentation des Projekts gibt es als PDF: [docs/Dokumentation.pdf](docs/Dokumentation.pdf) (Deutsch) und [docs/Documentation.pdf](docs/Documentation.pdf) (Englisch). Sie enthält die Recherche hinter dem Programm, alle Hinweise des Programms mit Erklärung und Links, ein Glossar, die Tests und alle Aufrufe.

## Selbst bauen

```
dotnet build src/Win10EndOfSupportAssistant -c Release
```

Das Projekt zielt auf .NET Framework 4.8 (WPF). Der Build funktioniert mit dem .NET SDK auch unter Linux (`EnableWindowsTargeting`). Offizielle Releases baut GitHub Actions unter Windows. Die Update-Liste erneuert `python3 tools/update_builds.py`.

## Einstellungen im Detail

Alle Einstellungen mit Registry-Pfaden, Wirkung und Rücknahme: [docs/SETTINGS.md](docs/SETTINGS.md#deutsch).

## Mitmachen

Fehlerberichte und Verbesserungen sind willkommen, besonders Testergebnisse von Windows 10 Home und von PCs mit und ohne ESU-Anmeldung. Die ESU-Statuswerte sind von Microsoft nicht dokumentiert; Rückmeldungen dazu helfen allen.
