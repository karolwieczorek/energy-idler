using System.Linq;
using FattestInc.Economy.API;
using FattestInc.Progression.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation.Factories {
    // A factory that is shown but still locked: what it needs and how far along the player is.
    public class FactoryShowedStateView : MonoBehaviour {
        [SerializeField] TMP_Text requiredAmountPerSecond;
        [SerializeField] FactoryIconView factory1Icon;
        [SerializeField] FactoryIconView factory2Icon;
        [SerializeField] FactoryIconView factory3Icon;

        [Header("Progress (optional)")]
        [SerializeField] TMP_Text nameLabel;
        [Tooltip("{0} is the factory name.")]
        [SerializeField] string nameFormat = "{0}";
        [SerializeField] Image iconImage;
        [SerializeField] TMP_Text progressLabel;
        [SerializeField] Image progressFill;
        [Tooltip("{0} current, {1} required.")]
        [SerializeField] string lifetimeEarnedFormat = "{0} / {1} lifetime energy";
        [SerializeField] string perSecondFormat = "{0} / {1} per second";
        [Tooltip("{0} current, {1} required, {2} factory name.")]
        [SerializeField] string factoryLevelFormat = "{2} level {0} / {1}";

        [HInject] FactoriesReferencer factoriesReferencer;
        [HInject] UnlockingHelper unlockingHelper;
        [HInject] EconomyDataStore economyDataStore;

        string factoryId;

        public void Init(IFactoryInfo factoryInfo) {
            factoryId = factoryInfo.FactoryId;
            if (nameLabel != null)
                nameLabel.text = string.Format(nameFormat, factoryInfo.FactoryName);
            if (iconImage != null)
                iconImage.sprite = factoryInfo.Icon;
        }

        void OnEnable() {
            economyDataStore.TotalEarned.Changed += RefreshProgress;
            RefreshProgress();
        }

        void OnDisable() {
            economyDataStore.TotalEarned.Changed -= RefreshProgress;
        }

        public void Hide() {
            gameObject.SetActive(false);
        }

        public void Show(UnlockingFactoriesData.UnlockingData unlockingData) {
            if (unlockingData == null) {
                Debug.LogError("Unlocking data is null.", this);
                return;
            }
            gameObject.SetActive(true);
            if (requiredAmountPerSecond != null) {
                // One label for the energy requirement: income per second if set, else lifetime earned.
                requiredAmountPerSecond.gameObject.SetActive(unlockingData.valuePerSecond > 0 || unlockingData.value > 0);
                requiredAmountPerSecond.text = unlockingData.valuePerSecond > 0
                    ? $"{NumbersFormattingUtil.FormatNumber((ulong)unlockingData.valuePerSecond)}/s"
                    : $"{NumbersFormattingUtil.FormatNumber(unlockingData.value)} earned";
            }

            SetupFactoryRequirement(factory1Icon, unlockingData.factory1Id, unlockingData.factory1Level);
            SetupFactoryRequirement(factory2Icon, unlockingData.factory2Id, unlockingData.factory2Level);
            SetupFactoryRequirement(factory3Icon, unlockingData.factory3Id, unlockingData.factory3Level);
            RefreshProgress();
        }

        void RefreshProgress() {
            if (string.IsNullOrEmpty(factoryId) || (progressLabel == null && progressFill == null))
                return;

            var progress = unlockingHelper.GetUnlockProgress(factoryId);
            if (progressFill != null)
                progressFill.fillAmount = progress.Fraction;
            if (progressLabel != null)
                progressLabel.text = FormatProgress(progress);
        }

        string FormatProgress(UnlockProgress progress) {
            var current = NumbersFormattingUtil.FormatNumber((ulong)progress.Current);
            var required = NumbersFormattingUtil.FormatNumber((ulong)progress.Required);
            switch (progress.Kind) {
                case UnlockProgressKind.LifetimeEarned:
                    return string.Format(lifetimeEarnedFormat, current, required);
                case UnlockProgressKind.PerSecond:
                    return string.Format(perSecondFormat, current, required);
                case UnlockProgressKind.FactoryLevel:
                    var factory = factoriesReferencer.Factories.FirstOrDefault(x => x.FactoryId == progress.FactoryId);
                    return string.Format(factoryLevelFormat, current, required, factory?.FactoryName ?? progress.FactoryId);
                default:
                    return "";
            }
        }

        void SetupFactoryRequirement(FactoryIconView factoryIconView, string factoryId, int factoryLevel) {
            if (factoryIconView == null)
                return;
            if (factoryId.IsNullOrWhitespace() || factoryLevel == 0) {
                factoryIconView.gameObject.SetActive(false);
                return;
            }

            var factoryLevelsData = factoriesReferencer.Factories.FirstOrDefault(x => x.FactoryId == factoryId);
            if (factoryLevelsData == null) {
                factoryIconView.gameObject.SetActive(false);
                Debug.LogError($"Could not find factory: {factoryId}", this);
                return;
            }

            factoryIconView.SetIcon(factoryLevelsData.Icon);
            factoryIconView.SetAmount(factoryLevel);
            factoryIconView.gameObject.SetActive(true);
        }
    }
}
