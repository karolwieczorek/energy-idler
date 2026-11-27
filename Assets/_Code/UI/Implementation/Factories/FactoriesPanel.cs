using System.Collections.Generic;
using FattestInc.Economy.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using Zenject;

namespace FattestInc.UI.Implementation.Factories {
    public class FactoriesPanel : MonoBehaviour {
        [SerializeField] FactoryView factoryViewPrefab;
        [SerializeField] Transform content;
        [Tooltip("Optional: clicker factories get their own prefab and parent. Without it they go into the grid.")]
        [SerializeField] FactoryView clickerViewPrefab;
        [SerializeField] Transform clickerContent;

        [Tooltip("Optional: \"6 of 10 unlocked\" summary of the idle factories.")]
        [SerializeField] TMP_Text summaryLabel;
        [Tooltip("{0} unlocked, {1} total.")]
        [SerializeField] string summaryFormat = "{0} of {1} unlocked";
        [Tooltip("Optional: tile after the cards counting the factories that are still hidden.")]
        [SerializeField] GameObject discoverTile;
        [SerializeField] TMP_Text discoverLabel;
        [Tooltip("{0} is the number of hidden factories.")]
        [SerializeField] string discoverFormat = "{0} more generators to discover";

        [HInject] DiContainer container;
        [HInject] FactoriesReferencer factoriesReferencer;
        [HInject] EconomyDataStore economyDataStore;

        readonly List<FactoryView> factoryViews = new();
        readonly List<ResourceFactory> idleFactories = new();

        void Start() {
            // The discover tile lives in the grid too; keep it.
            foreach (var child in content.GetChildren()) {
                if (discoverTile == null || child.gameObject != discoverTile)
                    child.gameObject.Destroy();
            }
            if (clickerContent != null && clickerViewPrefab != null)
                clickerContent.DestroyChildren();
            factoryViews.Clear();
            idleFactories.Clear();
            foreach (var factoryLevelsData in factoriesReferencer.Factories) {
                var isClicker = factoryLevelsData.FactoryType == FactoryType.Clicker;
                var useClickerPrefab = isClicker && clickerViewPrefab != null && clickerContent != null;
                var factoryView = useClickerPrefab
                    ? container.InstantiateTypedPrefab(clickerViewPrefab, clickerContent)
                    : container.InstantiateTypedPrefab(factoryViewPrefab, content);
                factoryView.Init(factoryLevelsData);
                factoryViews.Add(factoryView);

                if (!isClicker) {
                    var factory = economyDataStore.GetOrInitFactory(factoryLevelsData);
                    factory.State.Changed += RefreshSummary;
                    idleFactories.Add(factory);
                }
            }
            if (discoverTile != null)
                discoverTile.transform.SetAsLastSibling();

            // After this, each FactoryView follows its own factory's State changes.
            Refresh();
        }

        void OnDestroy() {
            foreach (var factory in idleFactories)
                factory.State.Changed -= RefreshSummary;
        }

        void Refresh() {
            foreach (var factoryView in factoryViews) {
                factoryView.RefreshUnlockedState();
            }
            RefreshSummary();
        }

        void RefreshSummary() {
            var unlocked = 0;
            var hidden = 0;
            foreach (var factory in idleFactories) {
                if (factory.State.Value == FactoryState.Unlocked)
                    unlocked++;
                else if (factory.State.Value == FactoryState.Hidden)
                    hidden++;
            }

            if (summaryLabel != null)
                summaryLabel.text = string.Format(summaryFormat, unlocked, idleFactories.Count);
            if (discoverTile != null) {
                discoverTile.SetActive(hidden > 0);
                if (discoverLabel != null)
                    discoverLabel.text = string.Format(discoverFormat, hidden);
            }
        }
    }
}
