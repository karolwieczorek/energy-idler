using System;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation.Factories {
    public class FactoryUpgradeButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler {
        [SerializeField] Image buttonBackgroundImage;
        [SerializeField] TMP_Text buttonText;
        [SerializeField] TMP_Text costText;
        [SerializeField] Button button;
        [Tooltip("Optional: cost text and its icon, hidden in states without a cost.")]
        [SerializeField] GameObject costRow;
        [SerializeField] Image costIcon;
        [Tooltip("Optional: \"in 43s\" under the cost while it can't be afforded.")]
        [SerializeField] TMP_Text timeToAffordText;
        [Tooltip("Optional: outline shown while the buy preview is visible.")]
        [SerializeField] GameObject previewOutline;

        [SerializeField] Data available;
        [SerializeField] Data unavailable;
        [SerializeField] Data max;

        bool isHovered;
        public bool IsHovered => button.interactable && isHovered;
        public event Action PointerEnter;
        public event Action PointerExit;

        [Button]
        [ContextMenu(nameof(ApplyAvailable))]
        public void ApplyAvailable() {
            Apply(available);
        }

        [Button]
        [ContextMenu(nameof(ApplyUnavailable))]
        public void ApplyUnavailable() {
            Apply(unavailable);
        }

        [Button]
        [ContextMenu(nameof(ApplyMax))]
        public void ApplyMax() {
            Apply(max);
        }

        void Apply(Data data) {
            buttonBackgroundImage.color = data.backgroundColor;
            buttonText.color = data.buttonTextColor;
            costText.color = data.costTextColor;
            if (costIcon != null)
                costIcon.color = data.costTextColor;
            if (costRow != null)
                costRow.SetActive(data.showCost);
            if (timeToAffordText != null) {
                timeToAffordText.color = data.buttonTextColor;
                timeToAffordText.gameObject.SetActive(data.showTimeToAfford && timeToAffordText.text.Length > 0);
            }
            button.interactable = data.buttonInteractable;
        }

        public void SetTimeToAfford(string text) {
            if (timeToAffordText == null)
                return;
            timeToAffordText.text = text;
            timeToAffordText.gameObject.SetActive(text.Length > 0);
        }

        public void SetPreview(bool isPreview) {
            if (previewOutline != null)
                previewOutline.SetActive(isPreview);
        }

        [System.Serializable]
        public class Data {
            public Color backgroundColor;
            public Color buttonTextColor;
            public Color costTextColor;
            public bool buttonInteractable;
            public bool showCost = true;
            public bool showTimeToAfford;
        }

        public void OnPointerEnter(PointerEventData eventData) {
            isHovered = true;
            if (button.interactable)
                PointerEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData) {
            isHovered = false;
            if (button.interactable)
                PointerExit?.Invoke();
        }
    }
}