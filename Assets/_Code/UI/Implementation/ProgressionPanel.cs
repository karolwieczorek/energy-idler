using System.Collections.Generic;
using FattestInc.Economy.API;
using FattestInc.Progression.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace FattestInc.UI.Implementation {
    // "Powering" column: the tier the income reaches now, progress to the next one, and the whole ladder.
    public class ProgressionPanel : MonoBehaviour {
        [SerializeField] ProgressionLevelView progressionLevelViewPrefab;
        [SerializeField] Transform content;

        [Header("Now powering")]
        [SerializeField] Image currentIcon;
        [SerializeField] TMP_Text currentName;
        [SerializeField] string nothingYetText = "Nothing yet";

        [Header("Next tier")]
        [SerializeField] TMP_Text nextName;
        [Tooltip("{0} is the next tier's name.")]
        [SerializeField] string nextNameFormat = "Next: {0}";
        [SerializeField] string allReachedText = "Every tier powered";
        [SerializeField] TMP_Text nextAmount;
        [Tooltip("{0} is the income, {1} the next tier's threshold.")]
        [SerializeField] string nextAmountFormat = "{0} / {1} per s";
        [SerializeField] Image nextFill;

        [HInject] DiContainer container;
        [HInject] EconomyReferencer economyReferencer;
        [HInject] EconomyDataStore economyDataStore;

        readonly List<ProgressionLevelView> viewsList = new();
        readonly List<ulong> thresholds = new();

        void OnEnable() {
            economyDataStore.CurrentAmountPerSecond.ChangedValue += OnCurrentAmountChanged;
        }

        void OnDisable() {
            economyDataStore.CurrentAmountPerSecond.ChangedValue -= OnCurrentAmountChanged;
        }

        void Start() {
            content.DestroyChildren();
            var progressionLevels = economyReferencer.ProgressionLevelsData.LevelsList;
            foreach (var levelData in progressionLevels) {
                var view = container.InstantiateTypedPrefab(progressionLevelViewPrefab, content);
                view.Init(levelData);
                // Highest tier on top.
                view.transform.SetAsFirstSibling();
                viewsList.Add(view);
                thresholds.Add(levelData.value);
            }
            Refresh(economyDataStore.CurrentAmountPerSecond.Value);
        }

        void OnCurrentAmountChanged(float value) {
            Refresh(value);
        }

        void Refresh(float income) {
            if (viewsList.Count == 0)
                return;

            var currentIndex = ProgressionMath.GetCurrentTierIndex(thresholds, income);
            var targetIndex = currentIndex + 1;
            for (var i = 0; i < viewsList.Count; i++) {
                if (i <= currentIndex)
                    viewsList[i].SetCompleted();
                else if (i == targetIndex)
                    viewsList[i].SetCurrent();
                else
                    viewsList[i].SetFuture();
            }

            var current = currentIndex >= 0 ? viewsList[currentIndex].LevelData : null;
            currentName.text = current != null ? current.name : nothingYetText;
            currentIcon.sprite = (current ?? viewsList[0].LevelData).sprite;
            currentIcon.color = current != null ? Color.white : new Color(1f, 1f, 1f, 0.35f);

            var incomeText = NumbersFormattingUtil.FormatNumber((ulong)income);
            if (targetIndex >= viewsList.Count) {
                nextName.text = allReachedText;
                nextAmount.text = $"{incomeText} per s";
                nextFill.fillAmount = 1f;
                return;
            }

            var target = viewsList[targetIndex].LevelData;
            var from = currentIndex >= 0 ? thresholds[currentIndex] : 0;
            nextName.text = string.Format(nextNameFormat, target.name);
            nextAmount.text = string.Format(nextAmountFormat, incomeText, NumbersFormattingUtil.FormatNumber(target.value));
            nextFill.fillAmount = ProgressionMath.GetLogProgress(income, from, target.value);
        }
    }
}
