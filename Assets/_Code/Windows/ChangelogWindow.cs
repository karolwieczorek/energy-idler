using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using FattestInc.Windows.General;
using UnityEngine;

namespace FattestInc.Windows {
    // "What's new": one card per changelog file, newest first. ChangelogGateSystem also opens it after an update.
    public class ChangelogWindow : SimpleWindow {
        [SerializeField] Transform listParent;
        [Tooltip("Inactive card used as a template for each version.")]
        [SerializeField] ChangelogVersionView versionTemplate;

        bool isBuilt;

        protected override void BeforeShowInitialize() {
            if (isBuilt)
                return;
            isBuilt = true;

            versionTemplate.gameObject.SetActive(false);
            var docs = LoadAll();
            for (var i = 0; i < docs.Count; i++) {
                var view = Instantiate(versionTemplate, listParent);
                view.gameObject.SetActive(true);
                view.Show(docs[i], isLatest: i == 0);
            }
        }

        static readonly Regex FileRx = new(@"^v(?<ver>\d+(\.\d+){1,2})_(?<date>\d{4}-\d{2}-\d{2})_(?<loc>[a-z]{2}(-[A-Z]{2})?)$",
            RegexOptions.Compiled);

        const string BulletPrefix = "•";

        [Serializable]
        public class ChangelogDoc
        {
            public Version Version;
            public DateTime Date;
            public string Locale;
            public string Body;
            public List<string> Items = new();

            // "29 Oct 2026"
            public string FormattedDate => FormatDate(Date);
        }

        public static string FormatDate(DateTime date) => date.ToString("d MMM yyyy", CultureInfo.InvariantCulture);

        // One item per "• " line. Other lines (old rich-text headers, blank lines) are skipped.
        public static List<string> ParseItems(string body) {
            var items = new List<string>();
            if (string.IsNullOrEmpty(body))
                return items;
            foreach (var rawLine in body.Split('\n')) {
                var line = rawLine.Trim();
                if (!line.StartsWith(BulletPrefix))
                    continue;
                var item = line.Substring(BulletPrefix.Length).Trim();
                if (item.Length > 0)
                    items.Add(item);
            }
            return items;
        }

        public static List<ChangelogDoc> LoadAll(string preferredLocale = "en")
        {
            var assets = Resources.LoadAll<TextAsset>("Changelog");
            var docs = new List<ChangelogDoc>();

            foreach (var asset in assets)
            {
                var match = FileRx.Match(asset.name);
                if (!match.Success)
                {
                    Debug.LogWarning($"Changelog file name invalid: {asset.name}");
                    continue;
                }

                var ver = new Version(match.Groups["ver"].Value);
                var date = DateTime.ParseExact(match.Groups["date"].Value, "yyyy-MM-dd", CultureInfo.InvariantCulture);
                var loc = match.Groups["loc"].Value;

                docs.Add(new ChangelogDoc
                {
                    Version = ver,
                    Date = date,
                    Locale = loc,
                    Body = asset.text,
                    Items = ParseItems(asset.text)
                });
            }

            // Filter by preferred locale, fallback to en
            var primary = docs.Where(d => d.Locale == preferredLocale).ToList();
            var fallback = docs.Where(d => d.Locale.StartsWith("en")).ToList();
            var merged = primary.Any() ? primary : fallback;

            return merged
                .OrderByDescending(d => d.Version)
                .ThenByDescending(d => d.Date)
                .ToList();
        }
    }
}
