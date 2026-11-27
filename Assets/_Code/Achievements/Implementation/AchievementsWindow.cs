using System;
using System.Collections.Generic;
using FattestInc.Achievements.API;
using FattestInc.Economy.API;
using FattestInc.Windows.General;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;

namespace FattestInc.Achievements.Implementation {
    public class AchievementsWindow : SimpleWindow {
        [SerializeField] Transform listParent;
        [Tooltip("Inactive row used as a template for each achievement.")]
        [SerializeField] AchievementEntryView entryTemplate;
        [SerializeField] TMP_Text summaryLabel;
        [Tooltip("{0} unlocked, {1} total.")]
        [SerializeField] string summaryFormat = "{0} of {1} unlocked";

        [HInject] AchievementsReferencer achievementsReferencer;
        [HInject] AchievementsDataStore achievementsDataStore;
        [HInject] EconomyDataStore economyDataStore;
        [HInject] EconomyReferencer economyReferencer;
        [HInject] FactoriesReferencer factoriesReferencer;

        readonly List<AchievementEntryView> entries = new();
        Func<string, int> getFactoryLevel;

        protected override void BeforeShowInitialize() {
            getFactoryLevel ??= GetFactoryLevel;
            var achievements = achievementsReferencer.Achievements;
            while (entries.Count < achievements.Count) {
                var entry = Instantiate(entryTemplate, listParent);
                entry.gameObject.SetActive(true);
                entries.Add(entry);
            }

            var unlockedCount = 0;
            for (var i = 0; i < achievements.Count; i++) {
                var achievement = achievements[i];
                var isUnlocked = achievementsDataStore.IsUnlocked(achievement.id);
                if (isUnlocked)
                    unlockedCount++;
                var progress = AchievementProgress.Get(achievement.condition, factoriesReferencer.Factories, getFactoryLevel,
                    economyDataStore.CurrentAmountPerSecond.Value, economyReferencer.ProgressionLevelsData.LevelsList);
                entries[i].Show(achievement, isUnlocked, progress);
            }

            if (summaryLabel != null)
                summaryLabel.text = string.Format(summaryFormat, unlockedCount, achievements.Count);
        }

        int GetFactoryLevel(string factoryId) {
            return economyDataStore.ResourceFactories.TryGetValue(factoryId, out var factory) ? factory.Level : 0;
        }
    }
}
