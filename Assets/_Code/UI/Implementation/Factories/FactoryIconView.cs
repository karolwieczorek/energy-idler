using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation.Factories {
    public class FactoryIconView : MonoBehaviour {
        [SerializeField] Image factoryIcon;
        [SerializeField] RectTransform amountPanel;
        [SerializeField] TMP_Text amountLabel;
        [SerializeField] Vector2 rebuildSizeDelta;
        [Tooltip("Added around the level text, e.g. for a pill-shaped badge.")]
        [SerializeField] Vector2 amountPadding;
        [SerializeField] float amountMinWidth;
        [Tooltip("Fixed badge height; 0 follows the text.")]
        [SerializeField] float amountFixedHeight;

        // Cached on first use (Awake doesn't run while a parent is inactive).
        Color? amountColor;

        public void SetPreview(bool isPreview, Color previewColor) {
            if (amountLabel == null)
                return;
            amountColor ??= amountLabel.color;
            amountLabel.color = isPreview ? previewColor : amountColor.Value;
        }

        public void SetIcon(Sprite icon) {
            factoryIcon.sprite = icon;
        }

        public void SetAmount(int factoryLevel) {
            if (amountPanel == null || amountLabel == null)
                return;
            amountPanel.sizeDelta = rebuildSizeDelta;
            amountLabel.text = $"{factoryLevel}";
            amountLabel.ForceMeshUpdate();
            Vector2 preferred = amountLabel.GetPreferredValues();
            amountPanel.sizeDelta = new Vector2(Mathf.Max(preferred.x + amountPadding.x, amountMinWidth),
                amountFixedHeight > 0 ? amountFixedHeight : preferred.y + amountPadding.y);
        }
    }
}