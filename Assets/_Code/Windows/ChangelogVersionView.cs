using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Windows {
    // One version card in the changelog: the latest one is highlighted, older ones are dimmer.
    public class ChangelogVersionView : MonoBehaviour {
        [SerializeField] Image background;
        [SerializeField] GameObject latestBorder;
        [SerializeField] GameObject newPill;
        [SerializeField] TMP_Text versionLabel;
        [Tooltip("{0} is the version.")]
        [SerializeField] string versionFormat = "Version {0}";
        [SerializeField] TMP_Text dateLabel;
        [SerializeField] Transform itemsParent;
        [Tooltip("Inactive bullet row: a dot Image and a text.")]
        [SerializeField] ChangelogItemView itemTemplate;

        [SerializeField] Style latest;
        [SerializeField] Style older;

        readonly List<ChangelogItemView> items = new();

        public void Show(ChangelogWindow.ChangelogDoc doc, bool isLatest) {
            var style = isLatest ? latest : older;
            background.color = style.backgroundColor;
            latestBorder.SetActive(isLatest);
            newPill.SetActive(isLatest);
            versionLabel.text = string.Format(versionFormat, doc.Version);
            versionLabel.fontSize = style.versionFontSize;
            dateLabel.text = doc.FormattedDate;

            itemTemplate.gameObject.SetActive(false);
            foreach (var text in doc.Items) {
                var item = Instantiate(itemTemplate, itemsParent);
                item.gameObject.SetActive(true);
                item.Show(text, style.textColor, style.dotColor);
                items.Add(item);
            }
        }

        [System.Serializable]
        public class Style {
            public Color backgroundColor;
            public float versionFontSize = 33f;
            public Color textColor = Color.white;
            public Color dotColor = Color.white;
        }
    }
}
