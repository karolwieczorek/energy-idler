using FattestInc.Economy.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;

namespace FattestInc.UI.Implementation {
    public class TotalPerSecondView : MonoBehaviour {
        [SerializeField] TMP_Text label;
        [Tooltip("{0} is the formatted income.")]
        [SerializeField] string format = "{0}/sec";
        [HInject] EconomyDataStore economyDataStore;

        void OnEnable() {
            OnAmountPerSecondChanged(economyDataStore.CurrentAmountPerSecond.Value);
            economyDataStore.CurrentAmountPerSecond.ChangedValue += OnAmountPerSecondChanged;
        }

        void OnDisable() {
            economyDataStore.CurrentAmountPerSecond.ChangedValue -= OnAmountPerSecondChanged;
        }

        void OnAmountPerSecondChanged(float amountPerSecond) {
            // if decimal is bigger than 0 (modulo from number) then just print number else print number with string format F1
            if (amountPerSecond < 1000) {
                var decimalAmount = amountPerSecond % 1;
                var numberToDraw = decimalAmount > 0 ? $"{amountPerSecond:F1}" : $"{amountPerSecond}";
                label.text = string.Format(format, numberToDraw);
            } else {
                label.text = string.Format(format, NumbersFormattingUtil.FormatNumber((ulong)amountPerSecond));
            }
        }
    }
}