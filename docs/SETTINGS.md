# All settings in detail

This list is generated from the program itself (`Win10EndOfSupportAssistant.exe --list`). Every setting is reversible: before the first change the program backs up the previous state and restores exactly that state on undo. Only what the program set itself is undone.

ID = name for the command line (`--apply`, `--undo`). "System" settings need administrator rights.

## Security

### Block unwanted apps (Microsoft Defender)

On private PCs Defender only detects adware and toolbar installers without blocking them. This setting arms the protection.

- ID: `pua`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
Set-MpPreference -PUAProtection Enabled
```

### Block unwanted downloads in Microsoft Edge

Edge blocks downloads of potentially unwanted apps.

**Note:** Edge will show “Managed by your organization” afterwards.

- ID: `edgepua`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
HKLM\SOFTWARE\Policies\Microsoft\Edge -> SmartScreenPuaEnabled = 1
```

### Enable Defender's three standard protection rules

Blocks abuse of vulnerable drivers, credential theft from Windows memory and persistence via WMI. Microsoft recommends these three rules without prior testing.

**Note:** Only effective while Microsoft Defender is the active antivirus.

- ID: `asr`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
Add-MpPreference -AttackSurfaceReductionRules_Ids 56a863a9-875e-4185-98a7-b882c64b5ce5,9e6c4e1f-7d60-472f-ba1a-a39ef669e4b2,e6db77e5-3df2-4cf1-b95a-636979351e5b -AttackSurfaceReductionRules_Actions Enabled,Enabled,Enabled
```

### Turn off AutoRun for all drives

USB sticks and CDs no longer launch programs by themselves.

- ID: `autorun`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer -> NoDriveTypeAutoRun = 255
```

### Remove the legacy SMBv1 network protocol

SMBv1 is insecure and was the entry point for WannaCry.

**Note:** Very old NAS devices, router shares and printers may no longer be reachable afterwards. Restart required.

- ID: `smb1`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
dism /online /disable-feature /featurename:SMB1Protocol /norestart
```

### Remove legacy PowerShell 2.0

Attackers use the old version to bypass protections of the new one. Current PowerShell stays.

- ID: `psv2`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
dism /online /disable-feature /featurename:MicrosoftWindowsPowerShellV2Root /norestart
```

### Turn off Windows Script Host

Script files (.vbs, .js) from email attachments can no longer be run by double-click.

**Note:** Some installers and older applications need the Script Host and will fail.

- ID: `wsh`
- Recommended: optional
- Scope: System (administrator rights)
- Change:

```
HKLM\SOFTWARE\Microsoft\Windows Script Host\Settings -> Enabled = 0
```

## Upgrade prompts

### Stay on Windows 10 (no upgrade offer to Windows 11)

Pins Windows 10 22H2 as the target version. Windows Update then no longer offers the upgrade to Windows 11. Security updates keep coming.

**Note:** Documented by Microsoft for Pro; reported to work on Home as well. It does not stop full-screen ads for new PCs.

- ID: `stay22h2`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> ProductVersion = Windows 10
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> TargetReleaseVersion = 1
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> TargetReleaseVersionInfo = 22H2
```

### Stop “Let's finish setting up your device”

Turns off the full-screen dialog that promotes Microsoft services after updates.

- ID: `scoobe`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement -> ScoobeSystemSettingEnabled = 0
```

### Turn off the welcome experience after updates

Windows no longer shows a “what's new” page after updates.

- ID: `welcome`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-310093Enabled = 0
```

### Turn off Windows Update campaign pop-ups (RUXIM)

Switches off the Windows component RUXIM, which arrives with update KB5001716. According to Microsoft, Windows uses it to show notices about end of support and missing hardware requirements; according to user reports also full-screen ads.

**Note:** Not documented by Microsoft. Whether this stops every full-screen ad could not be proven in the tests; according to user reports some pop-ups arrive another way. Legitimate Windows Update notices are suppressed too. An update of the component switches it back on; this page then shows “not active” again.

- ID: `ruxim`
- Recommended: optional
- Scope: System (administrator rights)
- Change:

```
schtasks /change /tn "\Microsoft\Windows\WindowsUpdate\RUXIM\PLUGScheduler" /disable
```

## Ads and suggestions

### Turn off app suggestions in the Start menu

Removes promoted apps from the Start menu.

- ID: `startads`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338388Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SystemPaneSuggestionsEnabled = 0
```

### Turn off tips, tricks and suggestions

No more hint notifications from Windows.

- ID: `tips`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338389Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SoftLandingEnabled = 0
```

### Turn off suggestions in Settings

Removes the recommendations in the Settings app.

- ID: `settingsads`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338393Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-353694Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-353696Enabled = 0
```

### Turn off tips and ads on the lock screen

The lock screen no longer shows “fun facts” overlays.

- ID: `lockscreen`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338387Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> RotatingLockScreenOverlayEnabled = 0
```

### No automatically installed apps

Windows no longer installs promoted apps unasked. Existing apps stay.

- ID: `silentapps`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SilentInstalledAppsEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> PreInstalledAppsEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> OemPreInstalledAppsEnabled = 0
```

### Turn off ads in File Explorer

No OneDrive and Office notices in Explorer.

- ID: `explorerads`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced -> ShowSyncProviderNotifications = 0
```

### Turn off promotional notifications

Turns off the “Suggested” notification source.

- ID: `toastads`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Windows.SystemToast.Suggested -> Enabled = 0
```

### Turn off web search (Bing) in the Start menu

Start menu search only finds programs, settings and files.

**Note:** Web search from the Start menu is no longer available.

- ID: `bing`
- Recommended: optional
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Search -> BingSearchEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\Search -> CortanaConsent = 0
```

## Privacy

### Turn off advertising ID and tailored experiences

Apps may no longer recognise you via an advertising ID; diagnostic data is not used for recommendations.

- ID: `adid`
- Recommended: yes
- Scope: User (no administrator rights)
- Change:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo -> Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy -> TailoredExperiencesWithDiagnosticDataEnabled = 0
```

### Limit diagnostic data to “Required”

On Home and Pro this is the honest minimum. Sending can only be switched off entirely on Enterprise and Education.

- ID: `telemetry`
- Recommended: yes
- Scope: System (administrator rights)
- Change:

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection -> AllowTelemetry = 1
```

---

<a name="deutsch"></a>

# Einstellungen im Detail

Diese Liste wird aus dem Programm selbst erzeugt (`Win10EndOfSupportAssistant.exe --list --lang de`). Jede Einstellung ist umkehrbar: Vor der ersten Änderung sichert das Programm den alten Zustand und stellt genau diesen beim Zurücknehmen wieder her. Zurückgenommen wird nur, was das Programm selbst gesetzt hat.

Kennung = Name für die Befehlszeile (`--apply`, `--undo`). Einstellungen im Bereich „System“ brauchen Administratorrechte.

## Sicherheit

### Unerwünschte Programme blockieren (Microsoft Defender)

Auf privaten PCs erkennt Defender Adware und Toolbar-Installer nur, blockiert sie aber nicht. Diese Einstellung schaltet den Schutz scharf.

- Kennung: `pua`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
Set-MpPreference -PUAProtection Enabled
```

### Unerwünschte Downloads in Microsoft Edge blockieren

Edge blockiert Downloads von potenziell unerwünschten Programmen.

**Hinweis:** Edge zeigt danach den Hinweis „Von Ihrer Organisation verwaltet“.

- Kennung: `edgepua`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
HKLM\SOFTWARE\Policies\Microsoft\Edge -> SmartScreenPuaEnabled = 1
```

### Drei Standard-Schutzregeln von Defender einschalten

Blockiert den Missbrauch verwundbarer Treiber, den Diebstahl von Anmeldedaten aus dem Windows-Speicher und das Einnisten über WMI. Microsoft empfiehlt diese drei Regeln ohne vorherige Tests.

**Hinweis:** Wirkt nur, solange Microsoft Defender der aktive Virenschutz ist.

- Kennung: `asr`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
Add-MpPreference -AttackSurfaceReductionRules_Ids 56a863a9-875e-4185-98a7-b882c64b5ce5,9e6c4e1f-7d60-472f-ba1a-a39ef669e4b2,e6db77e5-3df2-4cf1-b95a-636979351e5b -AttackSurfaceReductionRules_Actions Enabled,Enabled,Enabled
```

### Automatischen Start von Datenträgern abschalten

USB-Sticks und CDs starten keine Programme mehr von selbst.

- Kennung: `autorun`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
HKLM\SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\Explorer -> NoDriveTypeAutoRun = 255
```

### Veraltetes Netzwerkprotokoll SMBv1 entfernen

SMBv1 ist unsicher und war das Einfallstor für WannaCry.

**Hinweis:** Sehr alte Netzwerkspeicher (NAS), Router-Freigaben und Drucker sind danach eventuell nicht mehr erreichbar. Neustart nötig.

- Kennung: `smb1`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
dism /online /disable-feature /featurename:SMB1Protocol /norestart
```

### Alte PowerShell 2.0 entfernen

Angreifer nutzen die alte Version, um Schutzfunktionen der neuen zu umgehen. Die aktuelle PowerShell bleibt erhalten.

- Kennung: `psv2`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
dism /online /disable-feature /featurename:MicrosoftWindowsPowerShellV2Root /norestart
```

### Windows Script Host abschalten

Skriptdateien (.vbs, .js) aus E-Mail-Anhängen lassen sich nicht mehr per Doppelklick ausführen.

**Hinweis:** Manche Installationsprogramme und ältere Anwendungen brauchen den Script Host und scheitern dann.

- Kennung: `wsh`
- Empfohlen: optional
- Bereich: System (Administratorrechte)
- Eingriff:

```
HKLM\SOFTWARE\Microsoft\Windows Script Host\Settings -> Enabled = 0
```

## Upgrade-Hinweise

### Bei Windows 10 bleiben (kein Upgrade-Angebot auf Windows 11)

Legt Windows 10 22H2 als Zielversion fest. Windows Update bietet das Upgrade auf Windows 11 dann nicht mehr an. Sicherheitsupdates kommen weiter.

**Hinweis:** Von Microsoft für Pro dokumentiert; auf Home wirkt es laut Praxisberichten ebenfalls. Vollbild-Werbung für neue PCs verhindert es nicht.

- Kennung: `stay22h2`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> ProductVersion = Windows 10
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> TargetReleaseVersion = 1
HKLM\SOFTWARE\Policies\Microsoft\Windows\WindowsUpdate -> TargetReleaseVersionInfo = 22H2
```

### „Einrichtung Ihres Geräts abschließen“ nicht mehr anzeigen

Schaltet den Vollbild-Dialog ab, der nach Updates für Microsoft-Dienste wirbt.

- Kennung: `scoobe`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\UserProfileEngagement -> ScoobeSystemSettingEnabled = 0
```

### Willkommensseite nach Updates abschalten

Windows zeigt nach Updates keine „Neuigkeiten“-Seite mehr.

- Kennung: `welcome`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-310093Enabled = 0
```

### Kampagnen-Einblendungen von Windows Update abschalten (RUXIM)

Schaltet den Windows-Baustein RUXIM ab, der mit dem Update KB5001716 kommt. Über ihn blendet Windows laut Microsoft Hinweise zum Supportende und zu fehlenden Hardware-Voraussetzungen ein, laut Nutzerberichten auch Vollbild-Werbung.

**Hinweis:** Von Microsoft nicht dokumentiert. Ob das jede Vollbild-Werbung verhindert, ließ sich in den Tests nicht nachweisen; nach Nutzerberichten kommen manche Einblendungen auf anderem Weg. Auch berechtigte Hinweise von Windows Update entfallen. Ein Update des Bausteins schaltet ihn wieder ein; diese Seite zeigt dann wieder „nicht aktiv“.

- Kennung: `ruxim`
- Empfohlen: optional
- Bereich: System (Administratorrechte)
- Eingriff:

```
schtasks /change /tn "\Microsoft\Windows\WindowsUpdate\RUXIM\PLUGScheduler" /disable
```

## Werbung und Vorschläge

### App-Vorschläge im Startmenü abschalten

Entfernt die beworbenen Apps aus dem Startmenü.

- Kennung: `startads`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338388Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SystemPaneSuggestionsEnabled = 0
```

### Tipps, Tricks und Vorschläge abschalten

Keine Hinweis-Benachrichtigungen von Windows mehr.

- Kennung: `tips`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338389Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SoftLandingEnabled = 0
```

### Vorschläge in den Einstellungen abschalten

Entfernt die Empfehlungen in der Einstellungen-App.

- Kennung: `settingsads`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338393Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-353694Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-353696Enabled = 0
```

### Tipps und Werbung auf dem Sperrbildschirm abschalten

Der Sperrbildschirm zeigt keine „Wissenswertes“-Einblendungen mehr.

- Kennung: `lockscreen`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SubscribedContent-338387Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> RotatingLockScreenOverlayEnabled = 0
```

### Keine automatisch installierten Apps

Windows installiert keine beworbenen Apps mehr ungefragt. Vorhandene Apps bleiben.

- Kennung: `silentapps`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> SilentInstalledAppsEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> PreInstalledAppsEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\ContentDeliveryManager -> OemPreInstalledAppsEnabled = 0
```

### Werbung im Datei-Explorer abschalten

Keine OneDrive- und Office-Hinweise im Explorer.

- Kennung: `explorerads`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced -> ShowSyncProviderNotifications = 0
```

### Werbe-Benachrichtigungen abschalten

Schaltet die Benachrichtigungsquelle „Vorschläge“ ab.

- Kennung: `toastads`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Notifications\Settings\Windows.SystemToast.Suggested -> Enabled = 0
```

### Websuche (Bing) im Startmenü abschalten

Die Suche im Startmenü findet nur noch Programme, Einstellungen und Dateien.

**Hinweis:** Die Websuche aus dem Startmenü entfällt.

- Kennung: `bing`
- Empfohlen: optional
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\Search -> BingSearchEnabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\Search -> CortanaConsent = 0
```

## Datenschutz

### Werbe-ID und maßgeschneiderte Inhalte abschalten

Apps dürfen Sie nicht mehr über eine Werbe-ID wiedererkennen; Diagnosedaten werden nicht für Empfehlungen verwendet.

- Kennung: `adid`
- Empfohlen: ja
- Bereich: Benutzer (keine Administratorrechte)
- Eingriff:

```
HKCU\Software\Microsoft\Windows\CurrentVersion\AdvertisingInfo -> Enabled = 0
HKCU\Software\Microsoft\Windows\CurrentVersion\Privacy -> TailoredExperiencesWithDiagnosticDataEnabled = 0
```

### Diagnosedaten auf „Erforderlich“ begrenzen

Das ist auf Home und Pro das ehrliche Minimum. Ganz abschalten lässt sich die Übermittlung nur auf Enterprise und Education.

- Kennung: `telemetry`
- Empfohlen: ja
- Bereich: System (Administratorrechte)
- Eingriff:

```
HKLM\SOFTWARE\Policies\Microsoft\Windows\DataCollection -> AllowTelemetry = 1
```
