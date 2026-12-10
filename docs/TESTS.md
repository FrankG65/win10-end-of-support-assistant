# Test report (version 0.3.1, December 2026)

[Deutsche Fassung weiter unten](#deutsch)

## How the program is tested

The program is checked in virtual machines (VMs) running Windows 10 22H2. The VMs are installed unattended from four installation images: German and English, 64 and 32 bit each, in the Home and Pro editions. All runs are automated. The tables in this report are generated from the result files of the runs, not written by hand.

The **standard run** has eight steps in every VM:

1. Check of the PC as text and machine-readable (`--check`).
2. State of all settings before (`--list`). Up to version 0.2.0 there are 20, from version 0.3.0 there are 21.
3. Apply the eleven user settings without administrator rights.
4. Counter-check: a system setting without administrator rights must be refused.
5. Apply the system settings with administrator rights (nine, from version 0.3.0 ten), with a restore point requested.
6. State of all settings afterwards: all must be active.
7. Screenshots of all six pages of the user interface.
8. Undo everything. The state afterwards must match the state before exactly.

Three more checks were added: the run on a Windows 10 fully updated via Windows Update, operating the program with real mouse clicks including the User Account Control prompt, and the language switch.

## Freshly installed Windows 10, version 0.1.0

These three series ran with version 0.1.0. The first two check the build from the development machine, the third checks the file from release 0.1.0, which GitHub built itself and which is not bit-identical to the local build.

### VirtualBox 7.2.22

Installed state in all VMs: Windows 10 22H2, Build 19045.2965 (freshly installed, no updates).

| VM | Edition | Language | Bit | Check runs | Settings applied | Everything undone | Refused without admin rights | Screenshots | Result |
|---|---|---|---|---|---|---|---|---|---|
| Win10-Home-DE32 | Home | German | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| Win10-Home-EN64 | Home | English | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| Win10-Pro-EN32 | Pro | English | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| Win10-Pro-Test | Pro | German | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |

- Win10-Home-DE32: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- Win10-Home-EN64: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- Win10-Pro-EN32: no restore point (system protection is off after a fresh installation); the program reports this.
- Win10-Pro-Test: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).

### Hyper-V

Installed state in all VMs: Windows 10 22H2, Build 19045.2965 (freshly installed, no updates).

| VM | Edition | Language | Bit | Check runs | Settings applied | Everything undone | Refused without admin rights | Screenshots | Result |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-DE32 | Home | German | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Home-EN64 | Home | English | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Pro-DE64 | Pro | German | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Pro-EN32 | Pro | English | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |

- HV-Home-DE32: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Home-EN64: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Pro-DE64: no restore point (system protection is off after a fresh installation); the program reports this.
- HV-Pro-EN32: no restore point (system protection is off after a fresh installation); the program reports this.

### Hyper-V with the release file 0.1.0

Installed state in all VMs: Windows 10 22H2, Build 19045.2965 (freshly installed, no updates).

| VM | Edition | Language | Bit | Check runs | Settings applied | Everything undone | Refused without admin rights | Screenshots | Result |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-DE32 | Home | German | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Home-EN64 | Home | English | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Pro-DE64 | Pro | German | 64 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |
| HV-Pro-EN32 | Pro | English | 32 | yes | 20 of 20 | yes | yes | 6 of 6 | passed |

- HV-Home-DE32: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Home-EN64: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Pro-DE64: no restore point (system protection is off after a fresh installation); the program reports this.
- HV-Pro-EN32: no restore point (system protection is off after a fresh installation); the program reports this.

## Fully updated Windows 10, version 0.3.1

The two English VMs were updated via Windows Update as far as possible without ESU. That is the October 2025 level (build 19045.6456) plus the ESU licensing preparation package (KB5126256), which Windows Update offers by itself. Newer updates are only available to PCs enrolled in ESU. On this level the standard run was done with versions 0.2.0, 0.3.0 and 0.3.1. The table shows the run with 0.3.1; the runs with 0.2.0 and 0.3.0 had also passed in both VMs.

Installed state in all VMs: Windows 10 22H2, Build 19045.6456 (brought up to the last state available without ESU via Windows Update).

| VM | Edition | Language | Bit | Check runs | Settings applied | Everything undone | Refused without admin rights | Screenshots | Result |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | English | 64 | yes | 21 of 21 | yes | yes | 6 of 6 | passed |
| HV-Pro-EN32 | Pro | English | 32 | yes | 21 of 21 | yes | yes | 6 of 6 | passed |

- HV-Home-EN64: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Pro-EN32: no restore point (system protection is off after a fresh installation); the program reports this.

On the updated VMs the program correctly reports that the PC no longer receives security updates (14 missed Patch Tuesdays) and that Microsoft Defender protects the PC with current definitions. Before the update it had reported outdated definitions there.

### The release file 0.3.1 from GitHub

GitHub builds the program file of a release itself from the public source code. It is not bit-identical to the build from the development machine. The file `Win10EndOfSupportAssistant.exe` from release 0.3.1 was therefore downloaded on 10 December 2026, its SHA-256 checksum compared with the published one (it matches) and the standard run repeated with it in both updated VMs:

Installed state in all VMs: Windows 10 22H2, Build 19045.6456 (brought up to the last state available without ESU via Windows Update).

| VM | Edition | Language | Bit | Check runs | Settings applied | Everything undone | Refused without admin rights | Screenshots | Result |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | English | 64 | yes | 21 of 21 | yes | yes | 6 of 6 | passed |
| HV-Pro-EN32 | Pro | English | 32 | yes | 21 of 21 | yes | yes | 6 of 6 | passed |

- HV-Home-EN64: no restore point (system protection is off after a fresh installation); the program reports this; SMBv1 was enabled before the test and is enabled again after undo (initial state restored).
- HV-Pro-EN32: no restore point (system protection is off after a fresh installation); the program reports this.

The click test with the User Account Control prompt (next section) was also run with this release file.

### ESU status on the updated Windows

Microsoft does not document the ESU status values in the registry. On both updated VMs they could be observed on a real system for the first time:

- Right after the updates there was no entry. The program then reports "No ESU enrolment found".
- After Windows re-evaluated the status (`ClipESUConsumer.exe -evaluateEligibility`, the "Re-evaluate status" button in the program), both VMs had the values `ESUEligibility` = 2 and `ESUEligibilityResult` = 1. The program then reports "Not enrolled for security updates – the PC is eligible". This matches the meaning that was previously known only from community sources.
- Windows rates the VMs as eligible although they are not activated.

## Operating the program with the mouse, including the User Account Control prompt

A script operates the program in the signed-in session with real mouse clicks: open the "Hardening" page, scroll to the button, click "Apply selected settings" and confirm the program's own question with OK. Then the Windows User Account Control prompt appears. It lives on a protected desktop that no program can operate, so it is confirmed from outside with a key press on the VM's virtual keyboard. Before that, the VM screen is captured from outside. Afterwards a click on "Undo" reverts the first setting in the list, again with the prompt. Version 0.3.1 (most recently the release file from GitHub), fully updated Windows 10 (the same test had passed in both VMs with versions 0.2.0 and 0.3.0 before):

| VM | Edition | Bit | Active before | After clicking "Apply selected settings" and confirming the Windows prompt | After clicking "Undo" on the first setting | After clean-up | Windows prompt captured | Result |
|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | 64 | 0 | 18 of 21 | 17 of 21 | 0 | yes | passed |
| HV-Pro-EN32 | Pro | 32 | 1 | 18 of 21 | 17 of 21 | 1 | yes | passed |

Expected are 18 active settings after applying, because the program does not preselect the three optional settings, and 17 after undoing one setting. In the Pro VM one setting counts as fulfilled from the start, because SMBv1 is not installed on Windows 10 Pro. The program's message after applying was the same in both VMs: "Done. All changes were applied.", followed by the note that no restore point could be created. In the Home VM it also asked for a restart, because SMBv1 was removed there.

At the time of the test the 32-bit VM had German set as the Windows display language, although it was installed from the English image. The User Account Control prompt therefore appeared in German there. The program itself ran in English there too, its default.

## Language switch

Since version 0.2.0 the program starts in English, regardless of the language of Windows. The buttons "English" and "Deutsch" are at the bottom left. Checked with real mouse clicks, most recently with version 0.3.1:

| VM | First start in English | German after clicking "Deutsch" | Second start in German | English after clicking "English" | Result |
|---|---|---|---|---|---|
| HV-Home-EN64 | yes | yes | yes | yes | passed |
| HV-Pro-EN32 | yes | yes | yes | yes | passed |

In the 32-bit VM German was the Windows display language. The program started in English there as well.

## Full-screen ads and the RUXIM component

Since version 0.3.0 the program has an optional setting that switches off the Windows component RUXIM. It arrives with update KB5001716 and shows Windows Update notices, according to user reports also full-screen ads. What was checked:

- On both VMs updated via Windows Update, KB5001716 with RUXIM and the scheduled task PLUGScheduler is present. On a VM without updates both are absent.
- The setting disables the task, "Undo" enables it again. This is shown by the standard runs with versions 0.3.0 and 0.3.1 (table above: 21 instead of 20 settings are applied and undone there).
- If the component is started by hand after being switched off, it enables its own task again. After an update of KB5001716 the setting must therefore be expected to be reset. The program then shows it as "not active".
- **Not proven** is that the setting prevents the ads. The ads never appeared in the VMs, neither with nor without the setting. A user report from 2024 says that disabling the task did not help against the Copilot+ PC ads of that time.

## Differences between VirtualBox and Hyper-V

**For the program itself there is no difference.** In all four pairs (same image, same edition) the program reports the same findings, the same initial state of the 20 settings and the same result of applying and undoing under VirtualBox and under Hyper-V. Two deviations in the raw data have other causes:

- In the VirtualBox VM Win10-Pro-Test, SMBv1 was enabled during the test, in the Hyper-V VM it was not. This is a consequence of fault 1 (see below): the first, still faulty test run had switched SMBv1 on in that VM. The later runs then correctly restored that state.
- In Win10-Pro-EN32 Defender reports tamper protection as active, in HV-Pro-EN32 as inactive. The cause was not investigated. Windows probably switches it on some time after installation, and the VirtualBox VM had been running longer before the test.

The differences are in the virtualisation itself: set-up, speed and reliability on the test PC (Windows 11 Pro):

| Topic | VirtualBox 7.2.22 | Hyper-V |
|---|---|---|
| Requirement on the PC | Installing a program, no restart | Included in Windows 11 Pro, one restart to switch it on; not available on Windows Home |
| Coexistence with WSL 2 and core isolation | Poor. As long as the Windows hypervisor runs, VirtualBox only uses a slow fallback (log: "AMD-V is not available"). For full speed the hypervisor and memory integrity had to be switched off, which took two restarts and disabled WSL 2. | Good. Hyper-V, WSL 2 and core isolation run side by side; the PC stays in its normal security state. |
| Unattended Windows installation | Built in (`VBoxManage unattended install`), including guest additions | Not built in. A dedicated answer file was written and attached as a small ISO. |
| 32-bit Windows | works | works only with generation 1 VMs |
| Hangs during installation | In all four VMs. With the fallback one VM stopped twice at the boot logo. In both modes the VMs hung at the end of set-up, right after the guest additions were installed. Resetting the VM helped immediately every time. | None. All four VMs were fully set up after six to seven minutes. |
| Installation time | Could not be measured cleanly because the hangs dominated | six to seven minutes per VM, even with four installations in parallel |
| Running commands in the guest | Guest control (`VBoxManage guestcontrol`), runs in the signed-in session with normal rights | PowerShell Direct, runs with administrator rights and without network. For runs with normal rights a scheduled task in the signed-in session is used. |
| Screenshot from outside | Failed after the guest additions were installed; screenshots are therefore taken inside the guest | Works and also shows the User Account Control prompt |
| Pitfall | The hangs at the end of set-up. A watchdog script that detects the stall and resets the VM by itself has been written but not yet tried on a real installation. | After the first start Windows shows the "Networks" question, which covers screenshots. The answer file now suppresses it; this has not yet been tried on a new installation. |

For this project Hyper-V was the more reliable test environment. VirtualBox remains the choice if the PC only has Windows Home or if the VMs should also run on Linux.

The duration of the standard runs (VirtualBox about three and a half, Hyper-V just under five minutes per VM) is no speed comparison: the Hyper-V run waits longer before each screenshot. It was noticed that the first check after program start in a fresh VM was still running after 15 seconds and finished after 30 seconds.

## What the tests found in the program

The test runs with version 0.1.0 uncovered five faults. All are fixed. The tests with versions 0.2.0, 0.3.0 and 0.3.1 found no further fault in the program.

| No | Fault | Consequence for users | Fix |
|---|---|---|---|
| 1 | Undoing "Remove SMBv1" switched SMBv1 on, even if it had been off before. | An insecure protocol would have been enabled by the undo. | The program remembers the state before the change and restores exactly that. Only what the program set itself is undone. |
| 2 | "Turn off web search in the Start menu" failed without administrator rights. | The setting could not be applied as a normal user. | Instead of the protected policy branch the program now uses two values the user may write. |
| 3 | A failed restore point was reported as "requested". | Users would have relied on a restore point that does not exist. On a freshly installed Windows 10 system protection is off, so none is ever created there. | The program now says clearly that no restore point was created and points to its own backup. |
| 4 | The window stayed blank in the VM. | On PCs with old or faulty graphics drivers the program would have been unusable. | The user interface is now drawn without graphics acceleration. |
| 5 | The window was larger than a 1024 × 768 screen. | On old notebooks parts would have been unreachable. | The window adapts to the screen size. |

## What has not been tested

- **A real ESU enrolment.** It needs a Microsoft account, and this test is not planned. Only the state "eligible but not enrolled" has been checked. Whether the program recognises an enrolled PC correctly, and whether it reports "up to date" after the ESU updates, has not been checked.
- **German VMs on the updated level** and operating the German user interface by mouse. These checks only ran in the two English VMs.
- **The effect of the settings in daily use.** It has been checked that every value is set and restored. Whether ads really stop appearing only shows over days and was not observed.
- **The effect of the RUXIM setting on the full-screen ads.** See above.
- **Versions 0.2.0 to 0.3.1 under VirtualBox.** The new checks only ran under Hyper-V.
- **PCs with a third-party antivirus and business PCs in a domain.**

---

<a name="deutsch"></a>

# Testprotokoll (Version 0.3.1, Dezember 2026)

## Wie getestet wird

Das Programm wird in virtuellen Maschinen (VMs) mit Windows 10 22H2 geprüft, die unbeaufsichtigt aus vier Installationsabbildern entstehen: Deutsch und Englisch, je 64 und 32 Bit, in den Editionen Home und Pro. Alle Läufe sind automatisiert. Die Tabellen in diesem Protokoll werden aus den Ergebnisdateien der Läufe erzeugt, nicht von Hand geschrieben.

Der **Standardlauf** hat in jeder VM acht Schritte:

1. Prüfung des PCs als Text und maschinenlesbar (`--check`).
2. Zustand aller Einstellungen vorher (`--list`). Bis Version 0.2.0 sind es 20, ab Version 0.3.0 sind es 21.
3. Die elf Benutzer-Einstellungen ohne Administratorrechte setzen.
4. Gegenprobe: Eine Systemeinstellung ohne Administratorrechte muss abgelehnt werden.
5. Die Systemeinstellungen mit Administratorrechten setzen (neun, ab Version 0.3.0 zehn), mit angefordertem Wiederherstellungspunkt.
6. Zustand aller Einstellungen danach: alle müssen aktiv sein.
7. Bildschirmfotos aller sechs Seiten der Oberfläche.
8. Alles zurücknehmen. Der Zustand danach muss dem Zustand vorher genau entsprechen.

Dazu kommen drei weitere Prüfungen: der Lauf auf einem über Windows Update voll aktualisierten Windows 10, die Bedienung mit echten Mausklicks samt Rückfrage der Benutzerkontensteuerung und die Sprachwahl.

## Frisch installiertes Windows 10, Version 0.1.0

Diese drei Reihen liefen mit Version 0.1.0. Die ersten beiden prüfen den Build vom Entwicklungsrechner, die dritte die Datei aus dem Release 0.1.0, die GitHub selbst gebaut hat und die nicht bitgleich mit dem lokalen Build ist.

### VirtualBox 7.2.22

Installierter Stand in allen VMs: Windows 10 22H2, Build 19045.2965 (frisch installiert, ohne Updates).

| VM | Edition | Sprache | Bit | Prüfung läuft | Einstellungen gesetzt | Alles zurückgenommen | Ohne Adminrechte abgelehnt | Bilder | Ergebnis |
|---|---|---|---|---|---|---|---|---|---|
| Win10-Home-DE32 | Home | Deutsch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| Win10-Home-EN64 | Home | Englisch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| Win10-Pro-EN32 | Pro | Englisch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| Win10-Pro-Test | Pro | Deutsch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |

- Win10-Home-DE32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- Win10-Home-EN64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- Win10-Pro-EN32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.
- Win10-Pro-Test: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).

### Hyper-V

Installierter Stand in allen VMs: Windows 10 22H2, Build 19045.2965 (frisch installiert, ohne Updates).

| VM | Edition | Sprache | Bit | Prüfung läuft | Einstellungen gesetzt | Alles zurückgenommen | Ohne Adminrechte abgelehnt | Bilder | Ergebnis |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-DE32 | Home | Deutsch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Home-EN64 | Home | Englisch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-DE64 | Pro | Deutsch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-EN32 | Pro | Englisch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |

- HV-Home-DE32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Home-EN64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Pro-DE64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.
- HV-Pro-EN32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.

### Hyper-V mit der Release-Datei 0.1.0

Installierter Stand in allen VMs: Windows 10 22H2, Build 19045.2965 (frisch installiert, ohne Updates).

| VM | Edition | Sprache | Bit | Prüfung läuft | Einstellungen gesetzt | Alles zurückgenommen | Ohne Adminrechte abgelehnt | Bilder | Ergebnis |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-DE32 | Home | Deutsch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Home-EN64 | Home | Englisch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-DE64 | Pro | Deutsch | 64 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-EN32 | Pro | Englisch | 32 | ja | 20 von 20 | ja | ja | 6 von 6 | bestanden |

- HV-Home-DE32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Home-EN64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Pro-DE64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.
- HV-Pro-EN32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.

## Voll aktualisiertes Windows 10, Version 0.3.1

Die beiden englischen VMs wurden über Windows Update so weit aktualisiert, wie es ohne ESU geht. Das ist der Stand vom Oktober 2025 (Build 19045.6456) samt dem Vorbereitungspaket für die ESU-Lizenzierung (KB5126256), das Windows Update von selbst anbietet. Neuere Updates gibt es nur für PCs, die für ESU angemeldet sind. Auf diesem Stand lief der Standardlauf mit den Versionen 0.2.0, 0.3.0 und 0.3.1. Die Tabelle zeigt den Lauf mit 0.3.1; die Läufe mit 0.2.0 und 0.3.0 waren ebenfalls in beiden VMs bestanden.

Installierter Stand in allen VMs: Windows 10 22H2, Build 19045.6456 (über Windows Update auf den letzten Stand gebracht, den es ohne ESU gibt).

| VM | Edition | Sprache | Bit | Prüfung läuft | Einstellungen gesetzt | Alles zurückgenommen | Ohne Adminrechte abgelehnt | Bilder | Ergebnis |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | Englisch | 64 | ja | 21 von 21 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-EN32 | Pro | Englisch | 32 | ja | 21 von 21 | ja | ja | 6 von 6 | bestanden |

- HV-Home-EN64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Pro-EN32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.

Auf den aktualisierten VMs meldet das Programm richtig, dass der PC keine Sicherheitsupdates mehr erhält (14 fehlende Patchdays) und dass Microsoft Defender mit aktuellen Signaturen schützt. Vor dem Update hatte es dort veraltete Signaturen gemeldet.

### Die Release-Datei 0.3.1 von GitHub

Die Programmdatei eines Release baut GitHub selbst aus dem öffentlichen Quelltext. Sie ist nicht bitgleich mit dem Build vom Entwicklungsrechner. Die Datei `Win10EndOfSupportAssistant.exe` aus Release 0.3.1 wurde deshalb am 10.12.2026 heruntergeladen, ihre SHA-256-Prüfsumme mit der veröffentlichten verglichen (sie stimmt überein) und der Standardlauf mit ihr in beiden aktualisierten VMs wiederholt:

Installierter Stand in allen VMs: Windows 10 22H2, Build 19045.6456 (über Windows Update auf den letzten Stand gebracht, den es ohne ESU gibt).

| VM | Edition | Sprache | Bit | Prüfung läuft | Einstellungen gesetzt | Alles zurückgenommen | Ohne Adminrechte abgelehnt | Bilder | Ergebnis |
|---|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | Englisch | 64 | ja | 21 von 21 | ja | ja | 6 von 6 | bestanden |
| HV-Pro-EN32 | Pro | Englisch | 32 | ja | 21 von 21 | ja | ja | 6 von 6 | bestanden |

- HV-Home-EN64: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das; SMBv1 war vor dem Test aktiv und ist nach dem Zurücknehmen wieder aktiv (Ausgangszustand wiederhergestellt).
- HV-Pro-EN32: kein Wiederherstellungspunkt (Computerschutz ist nach einer frischen Installation aus), das Programm meldet das.

Auch der Bedientest mit der Rückfrage der Benutzerkontensteuerung (nächster Abschnitt) lief mit dieser Release-Datei.

### ESU-Status auf dem aktualisierten Windows

Die ESU-Statuswerte in der Registry sind von Microsoft nicht dokumentiert. Auf beiden aktualisierten VMs ließen sie sich zum ersten Mal an einem echten System beobachten:

- Direkt nach den Updates gab es keinen Eintrag. Das Programm meldet dann „Keine ESU-Anmeldung gefunden“.
- Nach der Neubewertung durch Windows (`ClipESUConsumer.exe -evaluateEligibility`, im Programm die Schaltfläche „Status neu bewerten“) standen in beiden VMs die Werte `ESUEligibility` = 2 und `ESUEligibilityResult` = 1. Das Programm meldet dann „Nicht für Sicherheitsupdates angemeldet – der PC ist berechtigt“. Das entspricht der Bedeutung, die bisher nur aus Community-Quellen bekannt war.
- Windows stuft die VMs als berechtigt ein, obwohl sie nicht aktiviert sind.

## Bedienung mit der Maus und Rückfrage der Benutzerkontensteuerung

Ein Skript bedient das Programm in der angemeldeten Sitzung mit echten Mausklicks: Seite „Hardening“ öffnen, bis zur Schaltfläche scrollen, „Apply selected settings“ anklicken und die Rückfrage des Programms mit OK bestätigen. Dann erscheint die Rückfrage der Windows-Benutzerkontensteuerung. Sie liegt auf einem geschützten Desktop, den kein Programm bedienen kann, und wird deshalb von außen mit einem Tastendruck über die virtuelle Tastatur der VM bestätigt. Vorher wird der Bildschirm der VM von außen fotografiert. Danach nimmt ein Klick auf „Undo“ die erste Einstellung der Liste wieder zurück, wieder mit Rückfrage. Version 0.3.1 (zuletzt mit der Release-Datei von GitHub), voll aktualisiertes Windows 10 (mit den Versionen 0.2.0 und 0.3.0 lief derselbe Test vorher ebenfalls in beiden VMs durch):

| VM | Edition | Bit | Aktiv vorher | Nach Klick auf „Apply selected settings“ und Bestätigen der Windows-Rückfrage | Nach Klick auf „Undo“ bei der ersten Einstellung | Nach dem Aufräumen | Windows-Rückfrage im Bild | Ergebnis |
|---|---|---|---|---|---|---|---|---|
| HV-Home-EN64 | Home | 64 | 0 | 18 von 21 | 17 von 21 | 0 | ja | bestanden |
| HV-Pro-EN32 | Pro | 32 | 1 | 18 von 21 | 17 von 21 | 1 | ja | bestanden |

Erwartet sind 18 aktive Einstellungen nach dem Anwenden, weil das Programm die drei optionalen Einstellungen nicht vorauswählt, und 17 nach dem Zurücknehmen einer Einstellung. In der Pro-VM gilt eine Einstellung von Anfang an als erfüllt, weil SMBv1 unter Windows 10 Pro nicht installiert ist. Die Meldung des Programms nach dem Anwenden lautete in beiden VMs: „Done. All changes were applied.“, gefolgt vom Hinweis, dass kein Wiederherstellungspunkt angelegt werden konnte. In der Home-VM kam die Bitte um einen Neustart hinzu, weil dort SMBv1 entfernt wurde.

In der 32-Bit-VM war zum Testzeitpunkt Deutsch als Anzeigesprache von Windows eingestellt, obwohl sie aus dem englischen Abbild installiert ist. Die Rückfrage der Benutzerkontensteuerung erschien dort deshalb auf Deutsch. Das Programm selbst lief auch dort auf Englisch, seiner Voreinstellung.

## Sprachwahl

Seit Version 0.2.0 startet das Programm auf Englisch, unabhängig von der Sprache von Windows. Unten links stehen die Schaltflächen „English“ und „Deutsch“. Geprüft mit echten Mausklicks, zuletzt mit Version 0.3.1:

| VM | Erster Start englisch | Nach Klick auf „Deutsch“ deutsch | Zweiter Start deutsch | Nach Klick auf „English“ englisch | Ergebnis |
|---|---|---|---|---|---|
| HV-Home-EN64 | ja | ja | ja | ja | bestanden |
| HV-Pro-EN32 | ja | ja | ja | ja | bestanden |

In der 32-Bit-VM war Deutsch die Anzeigesprache von Windows. Auch dort startete das Programm auf Englisch.

## Vollbild-Werbung und der Baustein RUXIM

Seit Version 0.3.0 hat das Programm eine optionale Einstellung, die den Windows-Baustein RUXIM abschaltet. Er kommt mit dem Update KB5001716 und blendet Hinweise von Windows Update ein, laut Nutzerberichten auch bildschirmfüllende Werbung. Geprüft wurde:

- Auf beiden über Windows Update aktualisierten VMs ist KB5001716 samt RUXIM und der geplanten Aufgabe PLUGScheduler vorhanden. Auf einer VM ohne Updates fehlt beides.
- Die Einstellung schaltet die Aufgabe ab, „Zurücknehmen“ schaltet sie wieder ein. Das zeigen die Standardläufe mit den Versionen 0.3.0 und 0.3.1 (Tabelle oben: dort sind 21 statt 20 Einstellungen gesetzt und zurückgenommen).
- Startet man den Baustein nach dem Abschalten von Hand, schaltet er seine Aufgabe selbst wieder ein. Nach einem Update von KB5001716 ist deshalb damit zu rechnen, dass die Einstellung zurückgesetzt ist. Das Programm zeigt sie dann als „nicht aktiv“.
- **Nicht nachgewiesen** ist, dass die Einstellung die Werbung verhindert. In den VMs erschien die Werbung nie, weder mit noch ohne die Einstellung. Ein Nutzerbericht von 2024 sagt, dass das Abschalten der Aufgabe gegen die damalige Werbung für Copilot+ PCs nicht half.

## Unterschiede zwischen VirtualBox und Hyper-V

**Für das Programm selbst gibt es keinen Unterschied.** In allen vier Paaren (gleiches Abbild, gleiche Edition) meldet das Programm unter VirtualBox und unter Hyper-V dieselben Befunde, denselben Ausgangszustand der 20 Einstellungen und dasselbe Ergebnis beim Setzen und Zurücknehmen. Zwei Abweichungen in den Rohdaten haben andere Ursachen:

- In der VirtualBox-VM Win10-Pro-Test war SMBv1 beim Test aktiv, in der Hyper-V-VM nicht. Das ist eine Folge von Fehler 1 (siehe unten): Der erste, noch fehlerhafte Testlauf hatte SMBv1 in dieser VM eingeschaltet. Die späteren Läufe haben diesen Zustand dann korrekt wiederhergestellt.
- In Win10-Pro-EN32 meldet Defender den Manipulationsschutz als aktiv, in HV-Pro-EN32 als inaktiv. Die Ursache wurde nicht untersucht. Vermutlich schaltet Windows ihn erst einige Zeit nach der Installation ein, und die VirtualBox-VM lief vor dem Test länger.

Die Unterschiede liegen in der Virtualisierung selbst, also in Einrichtung, Tempo und Zuverlässigkeit auf dem Test-PC (Windows 11 Pro):

| Punkt | VirtualBox 7.2.22 | Hyper-V |
|---|---|---|
| Voraussetzung auf dem PC | Installation eines Programms, kein Neustart | In Windows 11 Pro enthalten, ein Neustart zum Einschalten; auf Windows Home nicht verfügbar |
| Zusammenspiel mit WSL 2 und Kernisolierung | Schlecht. Solange der Windows-Hypervisor läuft, nutzt VirtualBox nur eine langsame Ersatztechnik (Protokoll: „AMD-V is not available“). Für volles Tempo mussten Hypervisor und Speicher-Integrität aus, das brauchte zwei Neustarts und legte WSL 2 lahm. | Gut. Hyper-V, WSL 2 und Kernisolierung laufen nebeneinander; der PC bleibt im normalen Sicherheitszustand. |
| Unbeaufsichtigte Windows-Installation | Eingebaut (`VBoxManage unattended install`), samt Gasterweiterungen | Nicht eingebaut. Dafür entstand eine eigene Antwortdatei, die als kleine ISO eingehängt wird. |
| 32-Bit-Windows | geht | geht nur mit VMs der Generation 1 |
| Hänger bei der Installation | Bei allen vier VMs. Mit Ersatztechnik blieb eine VM zweimal schon beim Startlogo stehen. In beiden Betriebsarten hingen die VMs am Ende der Einrichtung, direkt nach der Installation der Gasterweiterungen. Ein Zurücksetzen der VM half jedes Mal sofort. | Keiner. Alle vier VMs waren nach sechs bis sieben Minuten fertig eingerichtet. |
| Dauer der Installation | Nicht sauber messbar, weil die Hänger die Zeit bestimmten | sechs bis sieben Minuten je VM, auch bei vier Installationen gleichzeitig |
| Befehle im Gast ausführen | Gaststeuerung (`VBoxManage guestcontrol`), läuft in der angemeldeten Sitzung mit normalen Rechten | PowerShell Direct, läuft mit Administratorrechten und ohne Netzwerk. Für Läufe mit normalen Rechten dient eine geplante Aufgabe in der angemeldeten Sitzung. |
| Bildschirmfoto von außen | Schlug nach der Installation der Gasterweiterungen fehl; die Fotos entstehen deshalb im Gast | Geht und zeigt auch die Rückfrage der Benutzerkontensteuerung |
| Stolperstein | Die Hänger am Ende der Einrichtung. Ein Überwachungsskript, das den Stillstand erkennt und die VM selbst zurücksetzt, ist geschrieben, aber noch nicht an einer echten Installation erprobt. | Windows blendet nach dem ersten Start die Rückfrage „Netzwerke“ ein, die Bildschirmfotos verdeckt. Die Antwortdatei unterdrückt sie jetzt; an einer Neuinstallation ist das noch nicht erprobt. |

Für dieses Projekt war Hyper-V die zuverlässigere Testumgebung. VirtualBox bleibt die Wahl, wenn der PC nur Windows Home hat oder die VMs auch unter Linux laufen sollen.

Die Dauer der Standardläufe (VirtualBox etwa dreieinhalb, Hyper-V knapp fünf Minuten je VM) taugt nicht als Tempovergleich: Der Hyper-V-Lauf wartet vor jedem Bildschirmfoto länger. Dabei fiel auf, dass die erste Prüfung nach dem Programmstart in einer frischen VM nach 15 Sekunden noch lief und nach 30 Sekunden fertig war.

## Was die Tests am Programm gefunden haben

Die Testläufe mit Version 0.1.0 haben fünf Fehler aufgedeckt. Alle sind behoben. Die Tests mit den Versionen 0.2.0, 0.3.0 und 0.3.1 haben keinen weiteren Fehler im Programm gefunden.

| Nr | Fehler | Folge für Nutzer | Behebung |
|---|---|---|---|
| 1 | Beim Zurücknehmen von „SMBv1 entfernen“ wurde SMBv1 eingeschaltet, auch wenn es vorher aus war. | Ein unsicheres Protokoll wäre durch das Zurücknehmen erst aktiviert worden. | Das Programm merkt sich den Zustand vor der Änderung und stellt genau diesen wieder her. Zurückgenommen wird nur, was das Programm selbst gesetzt hat. |
| 2 | „Websuche im Startmenü abschalten“ scheiterte ohne Administratorrechte. | Die Einstellung ließ sich als normaler Benutzer nicht setzen. | Statt des geschützten Richtlinien-Zweigs nutzt das Programm jetzt zwei Werte, die der Benutzer selbst schreiben darf. |
| 3 | Ein gescheiterter Wiederherstellungspunkt wurde als „angefordert“ gemeldet. | Nutzer hätten sich auf einen Punkt verlassen, den es nicht gibt. Auf frisch installiertem Windows 10 ist der Computerschutz aus, dort entsteht nie einer. | Das Programm sagt jetzt klar, dass kein Punkt angelegt wurde, und weist auf die eigene Sicherung hin. |
| 4 | Das Fenster blieb in der VM leer. | Auf PCs mit alten oder fehlerhaften Grafiktreibern wäre das Programm unbenutzbar gewesen. | Die Oberfläche wird jetzt ohne Grafikbeschleunigung gezeichnet. |
| 5 | Das Fenster war größer als ein Bildschirm mit 1024 × 768 Punkten. | Auf alten Notebooks wären Teile nicht erreichbar gewesen. | Das Fenster passt sich an die Bildschirmgröße an. |

## Was nicht getestet wurde

- **Eine echte ESU-Anmeldung.** Sie braucht ein Microsoft-Konto. Dieser Test ist nicht vorgesehen. Geprüft ist nur der Zustand „berechtigt, aber nicht angemeldet“. Ob das Programm einen angemeldeten PC richtig erkennt und ob es nach den ESU-Updates „auf dem neuesten Stand“ meldet, ist nicht geprüft.
- **Deutsche VMs auf aktualisiertem Stand** und die Bedienung per Maus in der deutschen Oberfläche. Diese Prüfungen liefen nur in den beiden englischen VMs.
- **Wirkung der Einstellungen im Alltag.** Geprüft ist, dass jeder Wert gesetzt und wiederhergestellt wird. Ob danach tatsächlich keine Werbung mehr erscheint, zeigt sich erst über Tage und wurde nicht beobachtet.
- **Die Wirkung der Einstellung RUXIM auf die Vollbild-Werbung.** Siehe oben.
- **Die Versionen 0.2.0 bis 0.3.1 unter VirtualBox.** Die neuen Prüfungen liefen nur unter Hyper-V.
- **PCs mit fremdem Virenscanner und Firmen-PCs in einer Domäne.**
