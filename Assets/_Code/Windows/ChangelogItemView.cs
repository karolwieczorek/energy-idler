using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Windows {
    public class ChangelogItemView : MonoBehaviour {
        [SerializeField] Image dot;
        [SerializeField] TMP_Text label;

        public void Show(string text, Color textColor, Color dotColor) {
            label.text = text;
            label.color = textColor;
            dot.color = dotColor;
        }
    }
}
