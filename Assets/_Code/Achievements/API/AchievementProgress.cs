using System;
using System.Collections.Generic;
using FattestInc.Economy.API;
using FattestInc.Progression.API;

namespace FattestInc.Achievements.API {
    public struct AchievementProgressInfo {
        public float Fraction;
        public string Label;
    }

    // How far a locked achievement is, for the bar and label in the achievements window. Engine-free so it can be tested.
    public static class AchievementProgress {
        public static AchievementProgressInfo Get(AchievementCondition condition, IReadOnlyList<IFactoryData> factories,
            Func<string, int> getFactoryLevel, double incomePerSecond, IReadOnlyList<ProgressionLevelsData.LevelData> tiers) {
            return condition switch {
                AchievementCondition.ReachLastProgressionTier => GetTierProgress(tiers, incomePerSecond),
                AchievementCondition.MaxAllFactories => GetMaxedProgress(factories, getFactoryLevel),
                _ => new AchievementProgressInfo { Label = "" },
            };
        }

        // "Car · tier 3 of 8".
        public static AchievementProgressInfo GetTierProgress(IReadOnlyList<ProgressionLevelsData.LevelData> tiers, double incomePerSecond) {
            var count = tiers?.Count ?? 0;
            if (count == 0)
                return new AchievementProgressInfo { Label = "" };

            var thresholds = new List<ulong>(count);
            foreach (var tier in tiers)
                thresholds.Add(tier.value);
            var index = ProgressionMath.GetCurrentTierIndex(thresholds, incomePerSecond);
            var name = index >= 0 ? tiers[index].name : "Nothing yet";
            return new AchievementProgressInfo {
                Fraction = (index + 1) / (float)count,
                Label = $"{name} · tier {index + 1} of {count}",
            };
        }

        // "1 of 12 maxed".
        public static AchievementProgressInfo GetMaxedProgress(IReadOnlyList<IFactoryData> factories, Func<string, int> getFactoryLevel) {
            var count = factories?.Count ?? 0;
            if (count == 0)
                return new AchievementProgressInfo { Label = "" };

            var maxed = 0;
            foreach (var factory in factories) {
                if (!factory.HasNextLevel(getFactoryLevel(factory.FactoryId)))
                    maxed++;
            }
            return new AchievementProgressInfo { Fraction = maxed / (float)count, Label = $"{maxed} of {count} maxed" };
        }
    }
}
