using System.Collections.Generic;
using FattestInc.Economy.API;
using Hypnagogia.Utils;
using UnityEngine;

namespace FattestInc.UI.Implementation {
    // Segmented "Buy x1 / x10 / x100 / Max" control. One option button per BuyMultipleData entry.
    public class BuyMultipleSelectorView : MonoBehaviour {
        [SerializeField] BuyMultipleOptionView optionTemplate;
        [SerializeField] Transform content;

        [HInject] BuyMultipleReferencer buyMultipleReferencer;
        [HInject] BuyMultipleDataStore buyMultipleDataStore;

        readonly List<BuyMultipleOptionView> optionViews = new();

        void OnEnable() {
            if (optionViews.Count == 0)
                CreateOptions();
            buyMultipleDataStore.BuyMultipleUpdated += Refresh;
            Refresh(buyMultipleDataStore.CurrentBuyMultipleData);
        }

        void OnDisable() {
            buyMultipleDataStore.BuyMultipleUpdated -= Refresh;
        }

        void CreateOptions() {
            optionTemplate.gameObject.SetActive(false);
            foreach (var data in buyMultipleReferencer.BuyMultipleDataList) {
                var optionView = Instantiate(optionTemplate, content);
                optionView.gameObject.SetActive(true);
                optionView.Init(data, OnOptionClicked);
                optionViews.Add(optionView);
            }
        }

        void OnOptionClicked(BuyMultipleData data) {
            buyMultipleDataStore.SetBuyMultipleData(data);
        }

        void Refresh(BuyMultipleData selected) {
            foreach (var optionView in optionViews)
                optionView.SetSelected(optionView.Data == selected);
        }
    }
}
