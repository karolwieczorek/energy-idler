using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using FattestInc.Economy.API;
using FattestInc.Progression.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation.Factories {
    public class FactoryView : MonoBehaviour {
        [SerializeField] Button button;

        [SerializeField] FactoryIconView factoryIconView;
        [SerializeField] Image progressBar;
        [SerializeField] TMP_Text nameLabel;
        [SerializeField] TMP_Text valueLabel;
        [SerializeField] TMP_Text costLabel;
        [SerializeField] TMP_Text nextLevelValueDifferenceLabel;
        [SerializeField] TMP_Text timeLeftA;
        [SerializeField] TMP_Text timeLeftB;

        [SerializeField] GameObject idleContainer;
        [SerializeField] GameObject clickerContainer;
        [SerializeField] TMP_Text clickerButtonLabel;
        [SerializeField] Button clickerButton;

        [SerializeField] FactoryUpgradeButtonView factoryUpgradeButtonView;
        [SerializeField] GameObject unlockedState; 
        [SerializeField] FactoryShowedStateView factoryShowedStateView;
        [Tooltip("Colour of the values shown while hovering the buy button (what you get after buying).")]
        [SerializeField] Color previewColor = new(0.22745098f, 0.9137255f, 0f, 1f);

        [Tooltip("Optional separate '+' in front of the value, coloured together with it.")]
        [SerializeField] TMP_Text valuePrefixLabel;

        [Header("Formatting")]
        [Tooltip("Show output per second instead of per tick.")]
        [SerializeField] bool showValuePerSecond;
        [Tooltip("{0} is the formatted output.")]
        [SerializeField] string valueFormat = "{0}";
        [Tooltip("Shown instead of the output while the factory is level 0. Empty keeps the output.")]
        [SerializeField] string notBuiltText = "";
        [Tooltip("{0} is the formatted cost.")]
        [SerializeField] string costFormat = "Cost: {0}";
        [Tooltip("{0} is the amount bought, {1} the current level.")]
        [SerializeField] string buyFormat = "Buy {0}";
        [Tooltip("Used instead of buyFormat when buying more than one level. Empty uses buyFormat.")]
        [SerializeField] string buyMultipleFormat = "";
        [Tooltip("{1} is the current level.")]
        [SerializeField] string maxText = "";
        [Tooltip("Preview colour of the level badge (it sits on a dark background).")]
        [SerializeField] Color badgePreviewColor = new(0.22745098f, 0.9137255f, 0f, 1f);

        // Cached on first Refresh, before any preview colour is applied.
        Color? valueLabelColor;
        Color? valuePrefixLabelColor;
        Color? clickerButtonLabelColor;

        ResourceFactory factory;
        ResourceFactory Factory {
            get => factory;
            set {
                if (factory == value)
                    return;
                
                if (factory != null)
                    factory.State.Changed -= RefreshUnlockedState;
                factory = value;
                if (factory != null)
                    factory.State.Changed += RefreshUnlockedState;
            }
        }
        IFactoryData factoryLevelsData;

        [HInject] BuyMultipleHelper buyMultipleHelper;
        [HInject] BuyMultipleDataStore buyMultipleDataStore;
        [HInject] UnlockingHelper unlockingHelper;
        [HInject] EconomyDataStore economyDataStore;
        
        public string FactoryId { get; private set; }

        CancellationTokenSource cancellationTokenSource;

        void OnEnable() {
            button.onClick.AddListener(BuyUpgrade);
            if (clickerButton != null)
                clickerButton.onClick.AddListener(ClickerButtonClick);
            factoryUpgradeButtonView.PointerEnter += Refresh;
            factoryUpgradeButtonView.PointerExit += Refresh;
            buyMultipleDataStore.BuyMultipleUpdated += OnBuyMultipleUpdated;
            if (economyDataStore != null)
                economyDataStore.CurrentTotalAmount.Changed += Refresh;

            if (cancellationTokenSource != null) {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
            }

            cancellationTokenSource = new CancellationTokenSource();
            RefreshTimeTask(cancellationTokenSource.Token).Forget();
        }

        void OnDisable() {
            button.onClick.RemoveListener(BuyUpgrade);
            if (clickerButton != null)
                clickerButton.onClick.RemoveListener(ClickerButtonClick);
            factoryUpgradeButtonView.PointerEnter -= Refresh;
            factoryUpgradeButtonView.PointerExit -= Refresh;
            buyMultipleDataStore.BuyMultipleUpdated -= OnBuyMultipleUpdated;
            if (economyDataStore != null)
                economyDataStore.CurrentTotalAmount.Changed -= Refresh;
            
            if (cancellationTokenSource != null) {
                cancellationTokenSource.Cancel();
                cancellationTokenSource.Dispose();
                cancellationTokenSource = null;
            }
        }

        void OnBuyMultipleUpdated(BuyMultipleData _) {
            Refresh();
        }

        void BuyUpgrade() {
            if (economyDataStore == null || factoryLevelsData == null) {
                Debug.LogError("Missing economyDataStore or factoryLevelsData");
                var economy = economyDataStore == null ? "null" : economyDataStore.name;
                var factoryData = factoryLevelsData == null ? "null" : (factoryLevelsData as UnityEngine.Object)?.name;
                Debug.Log($"{economy}, {factoryData}");
                return;
            }

            if (factoryLevelsData.IsLastLevel(Factory.Level)) {
                Debug.LogError($"Last level - {Factory.Level}. Cant upgrade further. {factoryLevelsData.FactoryName}", this);
                return;
            }

            buyMultipleHelper.GetAmountForMultiBuy(factoryLevelsData, Factory.Level, out var amount, out var cost);
            // var cost = factoryLevelsData.GetCostForNextLevel(factory.Level);
            if (economyDataStore.TryBuy(cost)) {
                economyDataStore.AddOrUpgradeFactory(factoryLevelsData, amount);
                Refresh();
            } else {
                Debug.Log($"Not enough money to buy upgrade: current: {economyDataStore.CurrentTotalAmount.Value}, cost: {cost}");
            }
        }

        public void ClickerButtonClick() {
            economyDataStore.AddCurrency(factoryLevelsData.GetValueForLevel(Factory.Level));
        }

        void Update() {
            if (Factory == null)
                return;

            if (progressBar != null)
                progressBar.fillAmount = Factory.Level > 0 ? Factory.Progress : 0f;
        }

        public void Init(IFactoryData factoryLevelsData) {
            factoryIconView.SetIcon(factoryLevelsData.Icon);
            factoryShowedStateView.Init(factoryLevelsData);
            FactoryId = factoryLevelsData.FactoryId;
            nameLabel.text = factoryLevelsData.FactoryName;
            this.economyDataStore = economyDataStore;
            this.Factory = economyDataStore.GetOrInitFactory(factoryLevelsData);
            this.factoryLevelsData = factoryLevelsData;
            // factory type idle 
            if (idleContainer != null)
                idleContainer.SetActive(factoryLevelsData.FactoryType == FactoryType.Idle);
            if (clickerContainer != null)
                clickerContainer.SetActive(factoryLevelsData.FactoryType == FactoryType.Clicker);
            if (economyDataStore != null) {
                // OnEnable may already have subscribed; avoid refreshing twice per change.
                economyDataStore.CurrentTotalAmount.Changed -= Refresh;
                economyDataStore.CurrentTotalAmount.Changed += Refresh;
            }
            // idle state
            // factory type clicker 
            // clicker state
            Refresh();
        }

        void Refresh() {
            var hasNextLevel = factoryLevelsData.HasNextLevel(Factory.Level);
            var isPreview = factoryUpgradeButtonView.IsHovered && hasNextLevel;
            var shownLevel = Factory.Level;
            if (isPreview) {
                buyMultipleHelper.GetAmountForMultiBuy(factoryLevelsData, Factory.Level, out var previewAmount, out _);
                shownLevel += previewAmount;
            }

            valueLabel.text = shownLevel <= 0 && !string.IsNullOrEmpty(notBuiltText)
                ? notBuiltText
                : string.Format(valueFormat, FormatValue(shownLevel));
            if (clickerButtonLabel != null)
                clickerButtonLabel.text = $"+{FormatValue(shownLevel)}";
            factoryIconView.SetAmount(shownLevel);

            // Values after the purchase are shown in the preview colour so they don't read as current values.
            valueLabelColor ??= valueLabel.color;
            valueLabel.color = isPreview ? previewColor : valueLabelColor.Value;
            if (clickerButtonLabel != null) {
                clickerButtonLabelColor ??= clickerButtonLabel.color;
                clickerButtonLabel.color = isPreview ? previewColor : clickerButtonLabelColor.Value;
            }
            if (valuePrefixLabel != null) {
                valuePrefixLabelColor ??= valuePrefixLabel.color;
                valuePrefixLabel.color = isPreview ? previewColor : valuePrefixLabelColor.Value;
            }
            factoryIconView.SetPreview(isPreview, badgePreviewColor);
            factoryUpgradeButtonView.SetPreview(isPreview);

            if (!hasNextLevel) {
                factoryUpgradeButtonView.ApplyMax();
                if (!string.IsNullOrEmpty(maxText))
                    nextLevelValueDifferenceLabel.text = string.Format(maxText, 0, Factory.Level);
                return;
            }

            buyMultipleHelper.GetAmountForMultiBuy(factoryLevelsData, Factory.Level, out var amount, out var price);
            if (economyDataStore.HasEnoughMoney(price)) {
                factoryUpgradeButtonView.ApplyAvailable();
            }
            else {
                factoryUpgradeButtonView.ApplyUnavailable();
                var seconds = FactoryCardMath.GetSecondsToAfford(price, economyDataStore.CurrentTotalAmount.Value,
                    economyDataStore.CurrentAmountPerSecond.Value);
                factoryUpgradeButtonView.SetTimeToAfford(FactoryCardMath.FormatTimeToAfford(seconds));
            }

            costLabel.text = string.Format(costFormat, NumbersFormattingUtil.FormatNumber(price));
            var format = amount > 1 && !string.IsNullOrEmpty(buyMultipleFormat) ? buyMultipleFormat : buyFormat;
            nextLevelValueDifferenceLabel.text = string.Format(format, amount, Factory.Level);
        }

        string FormatValue(int level) {
            return showValuePerSecond
                ? FactoryCardMath.FormatPerSecond(FactoryCardMath.GetValuePerSecond(factoryLevelsData, level))
                : NumbersFormattingUtil.FormatNumber(factoryLevelsData.GetValueForLevel(level));
        }

        public void RefreshUnlockedState() {
            if (Factory == null) {
                Hide();
                return;
            }
            switch (Factory.State.Value) {
                case FactoryState.Hidden:
                    Hide();
                    break;
                case FactoryState.Shown:
                    ShowFactory();
                    break;
                case FactoryState.Unlocked:
                    Unlock();
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            return;

            void Hide() {
                // Debug.Log($"Hide: {FactoryId}", this);
                gameObject.SetActive(false);
            }

            void Unlock() {
                // Debug.Log($"Unlock: {FactoryId}", this);
                factoryShowedStateView.Hide();
                unlockedState.SetActive(true);
                gameObject.SetActive(true);
            }

            void ShowFactory() {
                // Debug.Log($"Show: {FactoryId}", this);
                unlockedState.SetActive(false);
                var unlockingData = unlockingHelper.GetUnlockingData(FactoryId);
                factoryShowedStateView.Show(unlockingData);
                gameObject.SetActive(true);
            }
        }

        async UniTaskVoid RefreshTimeTask(CancellationToken cancellationToken) {
            while (true) {
                await UniTask.WaitForSeconds(0.1f, cancellationToken: cancellationToken);
                if (cancellationToken.IsCancellationRequested)
                    return;
                if (Factory != null && timeLeftA != null && timeLeftB != null) {
                    if (Factory.Duration > 10) {
                        var timeSpan = TimeSpan.FromSeconds(Factory.TimeLeft);
                        var timeLabel = $"{timeSpan.TotalMinutes:0}:{timeSpan.Seconds}";
                        timeLeftA.text = timeLabel;
                        timeLeftB.text = timeLabel;
                    }
                    else {
                        // var timeSpan = TimeSpan.FromSeconds(factory.TimeLeft);
                        var timeLabel = $"{Factory.TimeLeft:F1}";
                        timeLeftA.text = timeLabel;
                        timeLeftB.text = timeLabel;
                    }
                }
            }
        }
    }
}