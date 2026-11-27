using System.Collections.Generic;
using FattestInc.Economy.API;
using FattestInc.Progression.API;
using Hypnagogia.Utils;
using UnityEngine;

namespace FattestInc.UI.Implementation.Factories {
    // "Next unlock" card: the first factory that is shown but still locked, with its progress.
    public class NextUnlockView : MonoBehaviour {
        [SerializeField] FactoryShowedStateView card;

        [HInject] FactoriesReferencer factoriesReferencer;
        [HInject] EconomyDataStore economyDataStore;
        [HInject] UnlockingHelper unlockingHelper;

        readonly List<ResourceFactory> factories = new();
        IFactoryData shownFactory;

        void Start() {
            foreach (var factoryData in factoriesReferencer.Factories) {
                var factory = economyDataStore.GetOrInitFactory(factoryData);
                factory.State.Changed += Refresh;
                factories.Add(factory);
            }
            Refresh();
        }

        void OnDestroy() {
            foreach (var factory in factories)
                factory.State.Changed -= Refresh;
        }

        void Refresh() {
            var next = FindNextLocked();
            if (next == null) {
                shownFactory = null;
                card.Hide();
                return;
            }

            if (next != shownFactory) {
                shownFactory = next;
                card.Init(next);
            }
            card.Show(unlockingHelper.GetUnlockingData(next.FactoryId));
        }

        IFactoryData FindNextLocked() {
            for (var i = 0; i < factories.Count; i++) {
                if (factories[i].State.Value == FactoryState.Shown)
                    return factoriesReferencer.Factories[i];
            }
            return null;
        }
    }
}
