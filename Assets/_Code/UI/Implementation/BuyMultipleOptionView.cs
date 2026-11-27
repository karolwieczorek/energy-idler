using System;
using FattestInc.Economy.API;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation {
    public class BuyMultipleOptionView : MonoBehaviour {
        [SerializeField] Button button;
        [SerializeField] Image background;
        [SerializeField] TMP_Text label;

        [SerializeField] Color selectedBackground = new(0.894f, 0.82f, 0.694f, 1f);
        [SerializeField] Color selectedText = new(0.184f, 0.149f, 0.122f, 1f);
        [SerializeField] Color normalBackground = new(0.894f, 0.82f, 0.694f, 0f);
        [SerializeField] Color normalText = new(0.894f, 0.82f, 0.694f, 1f);

        Action<BuyMultipleData> clicked;

        public BuyMultipleData Data { get; private set; }

        public void Init(BuyMultipleData data, Action<BuyMultipleData> onClicked) {
            Data = data;
            clicked = onClicked;
            label.text = data.label;
            button.onClick.RemoveListener(OnClick);
            button.onClick.AddListener(OnClick);
        }

        public void SetSelected(bool isSelected) {
            background.color = isSelected ? selectedBackground : normalBackground;
            label.color = isSelected ? selectedText : normalText;
        }

        void OnClick() {
            clicked?.Invoke(Data);
        }
    }
}
