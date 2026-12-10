using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Web.Script.Serialization;

namespace Win10EndOfSupportAssistant.Core
{
    public class BuildEntry { public DateTime Date; public int Ubr; public string Kb; public bool Regular; }

    /// <summary>Tabelle der bekannten Updates für Windows 10 22H2: eingebaut, optional online abgeglichen.</summary>
    public class BuildTable
    {
        public const string OnlineUrl = "https://raw.githubusercontent.com/FrankG65/win10-end-of-support-assistant/main/data/builds.json";
        public DateTime Stand, ConsumerEsuEnd = new DateTime(2027, 10, 12), WuCertDeadline = new DateTime(2027, 6, 19);
        public int LastRegularUbr = 6456;
        public List<BuildEntry> Builds = new List<BuildEntry>();
        public bool FromOnline;

        public BuildEntry Latest { get { return Builds.OrderBy(b => b.Ubr).LastOrDefault(); } }

        static string CachePath
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Win10EndOfSupportAssistant", "builds.json"); }
        }

        public static BuildTable Parse(string json)
        {
            var d = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(json);
            var t = new BuildTable();
            t.Stand = DateTime.Parse(Convert.ToString(d["stand"]));
            if (d.ContainsKey("consumerEsuEnde")) t.ConsumerEsuEnd = DateTime.Parse(Convert.ToString(d["consumerEsuEnde"]));
            if (d.ContainsKey("windowsUpdateZertifikatStichtag")) t.WuCertDeadline = DateTime.Parse(Convert.ToString(d["windowsUpdateZertifikatStichtag"]));
            if (d.ContainsKey("letztesRegulaeresUpdate")) t.LastRegularUbr = Convert.ToInt32(d["letztesRegulaeresUpdate"]);
            foreach (Dictionary<string, object> b in (System.Collections.ArrayList)d["builds"])
                t.Builds.Add(new BuildEntry {
                    Date = DateTime.Parse(Convert.ToString(b["datum"])), Ubr = Convert.ToInt32(b["ubr"]),
                    Kb = Convert.ToString(b["kb"]), Regular = Convert.ToString(b["art"]) == "B" });
            if (t.Builds.Count == 0) throw new InvalidDataException("leere Tabelle");
            return t;
        }

        /// <summary>Eingebaute Tabelle; ein neuerer Stand aus einem früheren Online-Abgleich hat Vorrang.</summary>
        public static BuildTable Load()
        {
            BuildTable t;
            using (var s = typeof(BuildTable).Assembly.GetManifestResourceStream("builds.json"))
            using (var r = new StreamReader(s)) t = Parse(r.ReadToEnd());
            try
            {
                if (File.Exists(CachePath))
                {
                    var c = Parse(File.ReadAllText(CachePath));
                    if (c.Stand > t.Stand) { c.FromOnline = true; t = c; }
                }
            }
            catch { }
            return t;
        }

        /// <summary>Lädt die Tabelle aus dem Projektarchiv. Es werden keine Daten über den PC gesendet.</summary>
        public static BuildTable RefreshOnline()
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            using (var wc = new WebClient())
            {
                wc.Headers[HttpRequestHeader.UserAgent] = "Win10EndOfSupportAssistant";
                var json = wc.DownloadString(OnlineUrl);
                var t = Parse(json);
                t.FromOnline = true;
                Directory.CreateDirectory(Path.GetDirectoryName(CachePath));
                File.WriteAllText(CachePath, json);
                var builtIn = Load();
                return t.Stand >= builtIn.Stand ? t : builtIn;
            }
        }

        /// <summary>Zweiter Dienstag des Monats (Patchday).</summary>
        public static DateTime PatchTuesday(int year, int month)
        {
            var d = new DateTime(year, month, 1);
            while (d.DayOfWeek != DayOfWeek.Tuesday) d = d.AddDays(1);
            return d.AddDays(7);
        }

        /// <summary>Gab es seit dem Stand der Tabelle schon einen weiteren Patchday?</summary>
        public bool IsStale(DateTime today)
        {
            var last = Latest.Date;
            var next = PatchTuesday(last.AddMonths(1).Year, last.AddMonths(1).Month);
            return today.Date > next.AddDays(1);
        }

        /// <summary>Anzahl der regulären Patchdays, die dem installierten Stand fehlen.</summary>
        public int MissedPatchdays(int ubr) { return Builds.Count(b => b.Regular && b.Ubr > ubr); }

        public BuildEntry InstalledEntry(int ubr) { return Builds.Where(b => b.Ubr <= ubr).OrderBy(b => b.Ubr).LastOrDefault(); }
    }
}
