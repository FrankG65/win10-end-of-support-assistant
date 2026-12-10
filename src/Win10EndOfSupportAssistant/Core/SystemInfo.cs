using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Runtime.InteropServices;
using System.Security.Principal;
using Microsoft.Win32;

namespace Win10EndOfSupportAssistant.Core
{
    /// <summary>Liest den Zustand des PCs. Alle Abfragen sind rein lesend und laufen ohne Administratorrechte.</summary>
    public class SystemInfo
    {
        // Betriebssystem
        public string ProductName = "", EditionId = "", DisplayVersion = "";
        public int Build, Ubr;
        public bool IsWindows10 { get { return Build >= 10240 && Build < 22000; } }
        public bool Is22H2 { get { return Build == 19045; } }
        public bool IsConsumerEdition
        {
            get
            {
                var e = EditionId.ToLowerInvariant();
                return e.StartsWith("core") || e.StartsWith("professional");
            }
        }
        public bool DomainJoined, IsElevated, UserIsAdmin, MicrosoftAccountLogon;
        public DateTime? LastUpdateInstalled;
        public string LastUpdateTitle = "";

        // ESU
        public int EsuEligibility = -1, EsuResult = -1, EsuDeviceStatus = -1;
        public bool EsuComponentsPresent;
        public int CommercialEsuYear; // 0 = keine

        // Defender und Virenschutz
        public bool DefenderAvailable, DefenderEnabled, RealTimeProtection, TamperProtection;
        public int SignatureAgeDays = -1, PuaProtection = -1, MapsReporting = -1;
        public List<string> ThirdPartyAntivirus = new List<string>();
        public Dictionary<string, int> AsrRules = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        // Sicherheit allgemein
        public bool? SecureBootEnabled; public string UefiCa2023Status = "";
        public bool IsUefi; public int TpmState = -1; // -1 unbekannt, 0 keins, 1 = 1.2, 2 = 2.0
        public bool ZeroPatchInstalled, FirewallAllOn = true, UacEnabled = true;
        public int Smb1State = -1, PsV2State = -1; // 1 = aktiv, 2 = deaktiviert
        public string OfficeUnsupported = "";

        // Hardware
        public string CpuName = ""; public double RamGb, SystemDiskGb;
        public bool Sse42, Is64Bit;

        public static RegistryKey Hklm() { return RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry64); }
        public static RegistryKey Hkcu() { return RegistryKey.OpenBaseKey(RegistryHive.CurrentUser, RegistryView.Registry64); }

        static object Reg(RegistryKey root, string path, string name)
        {
            try { using (var k = root.OpenSubKey(path)) return k == null ? null : k.GetValue(name); }
            catch { return null; }
        }
        static int RegInt(RegistryKey root, string path, string name, int fallback)
        {
            var v = Reg(root, path, name);
            try { return v == null ? fallback : Convert.ToInt32(v); } catch { return fallback; }
        }

        public static SystemInfo Collect()
        {
            var s = new SystemInfo();
            Step(() => s.ReadOs());
            Step(() => s.ReadEsu());
            Step(() => s.ReadDefender());
            Step(() => s.ReadSecurity());
            Step(() => s.ReadHardware());
            Step(() => s.ReadUpdateHistory());
            return s;
        }
        static void Step(Action a) { try { a(); } catch { /* einzelne Abfragen dürfen ausfallen */ } }

        void ReadOs()
        {
            using (var hklm = Hklm())
            {
                const string cv = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion";
                ProductName = Convert.ToString(Reg(hklm, cv, "ProductName") ?? "");
                EditionId = Convert.ToString(Reg(hklm, cv, "EditionID") ?? "");
                DisplayVersion = Convert.ToString(Reg(hklm, cv, "DisplayVersion") ?? Reg(hklm, cv, "ReleaseId") ?? "");
                int.TryParse(Convert.ToString(Reg(hklm, cv, "CurrentBuild") ?? "0"), out Build);
                Ubr = RegInt(hklm, cv, "UBR", 0);
                if (Build >= 22000) ProductName = ProductName.Replace("Windows 10", "Windows 11");
                var last = Convert.ToString(Reg(hklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Authentication\LogonUI", "LastLoggedOnUser") ?? "");
                MicrosoftAccountLogon = last.StartsWith("MicrosoftAccount\\", StringComparison.OrdinalIgnoreCase);
                UacEnabled = RegInt(hklm, @"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", "EnableLUA", 1) != 0;
            }
            Is64Bit = Environment.Is64BitOperatingSystem;
            using (var id = WindowsIdentity.GetCurrent())
            {
                IsElevated = new WindowsPrincipal(id).IsInRole(WindowsBuiltInRole.Administrator);
                UserIsAdmin = IsElevated || Native.TokenElevationType(id.Token) == 3;
            }
            foreach (ManagementObject o in new ManagementObjectSearcher("SELECT PartOfDomain, TotalPhysicalMemory FROM Win32_ComputerSystem").Get())
            {
                DomainJoined = Convert.ToBoolean(o["PartOfDomain"]);
                RamGb = Convert.ToDouble(o["TotalPhysicalMemory"]) / (1024.0 * 1024 * 1024);
            }
        }

        void ReadEsu()
        {
            var sys = Environment.GetFolderPath(Environment.SpecialFolder.System);
            if (Environment.Is64BitOperatingSystem && !Environment.Is64BitProcess)
                sys = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Sysnative");
            EsuComponentsPresent = File.Exists(Path.Combine(sys, "ConsumerESUMgr.dll")) && File.Exists(Path.Combine(sys, "ClipESUConsumer.exe"));
            using (var hkcu = Hkcu())
            {
                const string p = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Windows\ConsumerESU";
                EsuEligibility = RegInt(hkcu, p, "ESUEligibility", -1);
                EsuResult = RegInt(hkcu, p, "ESUEligibilityResult", -1);
            }
            using (var hklm = Hklm())
                EsuDeviceStatus = RegInt(hklm, @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\SoftwareProtectionPlatform\ESU", "Win10ConsumerESUStatus", -1);

            var ids = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase) {
                { "f520e45e-7413-4a34-a497-d2765967d094", 1 },
                { "1043add5-23b1-4afb-9a0f-64343c8f3f8d", 2 },
                { "83d49986-add3-41d7-ba33-87c7bfb5c0fb", 3 } };
            foreach (ManagementObject o in new ManagementObjectSearcher(
                "SELECT ID, LicenseStatus FROM SoftwareLicensingProduct WHERE PartialProductKey IS NOT NULL").Get())
            {
                int year;
                if (ids.TryGetValue(Convert.ToString(o["ID"]), out year) && Convert.ToInt32(o["LicenseStatus"]) == 1)
                    CommercialEsuYear = Math.Max(CommercialEsuYear, year);
            }
        }

        void ReadDefender()
        {
            try
            {
                foreach (ManagementObject o in new ManagementObjectSearcher(@"root\SecurityCenter2", "SELECT displayName FROM AntiVirusProduct").Get())
                {
                    var n = Convert.ToString(o["displayName"]);
                    if (n.IndexOf("Defender", StringComparison.OrdinalIgnoreCase) < 0 && !ThirdPartyAntivirus.Contains(n)) ThirdPartyAntivirus.Add(n);
                }
            }
            catch { }
            var scope = @"root\Microsoft\Windows\Defender";
            foreach (ManagementObject o in new ManagementObjectSearcher(scope, "SELECT * FROM MSFT_MpComputerStatus").Get())
            {
                DefenderAvailable = true;
                DefenderEnabled = Convert.ToBoolean(o["AntivirusEnabled"]);
                RealTimeProtection = Convert.ToBoolean(o["RealTimeProtectionEnabled"]);
                TamperProtection = Convert.ToBoolean(o["IsTamperProtected"]);
                var age = Convert.ToInt64(o["AntivirusSignatureAge"]);
                SignatureAgeDays = age > 10000 ? -1 : (int)age;
            }
            if (!DefenderEnabled) return;
            foreach (ManagementObject o in new ManagementObjectSearcher(scope, "SELECT * FROM MSFT_MpPreference").Get())
            {
                PuaProtection = Convert.ToInt32(o["PUAProtection"]);
                MapsReporting = Convert.ToInt32(o["MAPSReporting"]);
                var ids = o["AttackSurfaceReductionRules_Ids"] as string[];
                var acts = o["AttackSurfaceReductionRules_Actions"] as byte[];
                if (ids != null && acts != null)
                    for (int i = 0; i < ids.Length && i < acts.Length; i++) AsrRules[ids[i]] = acts[i];
            }
        }

        void ReadSecurity()
        {
            using (var hklm = Hklm())
            {
                var sb = Reg(hklm, @"SYSTEM\CurrentControlSet\Control\SecureBoot\State", "UEFISecureBootEnabled");
                if (sb != null) SecureBootEnabled = Convert.ToInt32(sb) == 1;
                UefiCa2023Status = Convert.ToString(Reg(hklm, @"SYSTEM\CurrentControlSet\Control\SecureBoot\Servicing", "UEFICA2023Status") ?? "");
                using (var k = hklm.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\0patchService")) ZeroPatchInstalled = k != null;
                foreach (var prof in new[] { "DomainProfile", "StandardProfile", "PublicProfile" })
                    if (RegInt(hklm, @"SYSTEM\CurrentControlSet\Services\SharedAccess\Parameters\FirewallPolicy\" + prof, "EnableFirewall", 1) == 0) FirewallAllOn = false;
                var c2r = Convert.ToString(Reg(hklm, @"SOFTWARE\Microsoft\Office\ClickToRun\Configuration", "ProductReleaseIds") ?? "");
                foreach (var y in new[] { "2016", "2019", "2021" })
                    if (c2r.IndexOf(y + "Retail", StringComparison.OrdinalIgnoreCase) >= 0 || c2r.IndexOf(y + "Volume", StringComparison.OrdinalIgnoreCase) >= 0)
                        OfficeUnsupported = "Office " + y;
            }
            IsUefi = Native.FirmwareIsUefi();
            foreach (ManagementObject o in new ManagementObjectSearcher(
                "SELECT Name, InstallState FROM Win32_OptionalFeature WHERE Name='SMB1Protocol' OR Name='MicrosoftWindowsPowerShellV2Root'").Get())
            {
                var st = Convert.ToInt32(o["InstallState"]);
                if (Convert.ToString(o["Name"]) == "SMB1Protocol") Smb1State = st; else PsV2State = st;
            }
            try
            {
                TpmState = 0;
                foreach (ManagementObject o in new ManagementObjectSearcher(@"root\CIMV2\Security\MicrosoftTpm", "SELECT SpecVersion FROM Win32_Tpm").Get())
                {
                    var v = Convert.ToString(o["SpecVersion"]);
                    TpmState = v.StartsWith("2.") ? 2 : 1;
                }
            }
            catch { TpmState = -1; }
            if (TpmState <= 0)
            {
                // Ohne Administratorrechte ist Win32_Tpm oft gesperrt; der Gerätetreiber verrät das TPM trotzdem.
                using (var hklm = Hklm())
                using (var k = hklm.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\TPM\WMI"))
                {
                    var noAction = k == null ? null : k.GetValue("NoActionRequired");
                    using (var e = hklm.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\TPM\Enum"))
                    {
                        var count = e == null ? 0 : Convert.ToInt32(e.GetValue("Count") ?? 0);
                        if (count > 0 && TpmState < 1) TpmState = 9; // vorhanden, Version unbekannt
                        else if (count == 0 && TpmState == -1) TpmState = 0;
                    }
                }
            }
        }

        void ReadHardware()
        {
            foreach (ManagementObject o in new ManagementObjectSearcher("SELECT Name FROM Win32_Processor").Get())
                CpuName = Convert.ToString(o["Name"]).Trim();
            Sse42 = Native.IsProcessorFeaturePresent(38);
            try
            {
                var d = new DriveInfo(Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.Windows)));
                SystemDiskGb = d.TotalSize / (1024.0 * 1024 * 1024);
            }
            catch { }
        }

        void ReadUpdateHistory()
        {
            // Windows Update Agent: jüngstes erfolgreich installiertes Qualitätsupdate
            var t = Type.GetTypeFromProgID("Microsoft.Update.Session");
            if (t == null) return;
            dynamic session = Activator.CreateInstance(t);
            dynamic searcher = session.CreateUpdateSearcher();
            int n = searcher.GetTotalHistoryCount();
            if (n <= 0) return;
            dynamic hist = searcher.QueryHistory(0, Math.Min(n, 60));
            foreach (dynamic h in hist)
            {
                string title = h.Title ?? "";
                if ((int)h.ResultCode != 2) continue;
                if (title.IndexOf("KB", StringComparison.OrdinalIgnoreCase) < 0) continue;
                if (title.IndexOf("Defender", StringComparison.OrdinalIgnoreCase) >= 0 || title.IndexOf("Security Intelligence", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                DateTime d = h.Date;
                if (LastUpdateInstalled == null || d > LastUpdateInstalled) { LastUpdateInstalled = d.ToLocalTime(); LastUpdateTitle = title; }
            }
        }
    }

    public static class Native
    {
        [DllImport("kernel32.dll")] public static extern bool IsProcessorFeaturePresent(uint feature);
        [DllImport("kernel32.dll")] static extern bool GetFirmwareType(out uint type);
        [DllImport("advapi32.dll", SetLastError = true)]
        static extern bool GetTokenInformation(IntPtr token, int cls, out int info, int len, out int retLen);
        [DllImport("kernel32.dll")] public static extern bool AttachConsole(int pid);

        public static bool FirmwareIsUefi() { uint t; try { return GetFirmwareType(out t) && t == 2; } catch { return false; } }
        /// <summary>1 = Standard, 2 = voll erhöht, 3 = eingeschränkter Administrator.</summary>
        public static int TokenElevationType(IntPtr token)
        {
            int v, len; return GetTokenInformation(token, 18, out v, 4, out len) ? v : 0;
        }
    }
}
