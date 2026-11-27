using System.Collections.Generic;
using FattestInc.Achievements.API;
using FattestInc.Economy.API;
using FattestInc.Progression.API;
using NUnit.Framework;

namespace FattestInc.Tests {
    public class AchievementProgressTests {
        static readonly List<ProgressionLevelsData.LevelData> Tiers = new() {
            new ProgressionLevelsData.LevelData { name = "Phone", value = 200 },
            new ProgressionLevelsData.LevelData { name = "Fridge", value = 1_000 },
            new ProgressionLevelsData.LevelData { name = "Car", value = 10_000 },
            new ProgressionLevelsData.LevelData { name = "Globe", value = 1_000_000 },
        };

        static readonly List<IFactoryData> Factories = new() {
            new FormulaFactory { factoryId = "a", maxLevel = 3 },
            new FormulaFactory { factoryId = "b", maxLevel = 5 },
            new FormulaFactory { factoryId = "c", maxLevel = 5 },
        };

        [Test]
        public void TierProgress_NamesCurrentTier() {
            var progress = AchievementProgress.GetTierProgress(Tiers, 15_000);
            Assert.AreEqual("Car · tier 3 of 4", progress.Label);
            Assert.AreEqual(0.75f, progress.Fraction, 1e-5);
        }

        [Test]
        public void TierProgress_NoTierYet() {
            var progress = AchievementProgress.GetTierProgress(Tiers, 10);
            Assert.AreEqual("Nothing yet · tier 0 of 4", progress.Label);
            Assert.AreEqual(0f, progress.Fraction);
        }

        [Test]
        public void MaxedProgress_CountsFactoriesAtMax() {
            var levels = new Dictionary<string, int> { ["a"] = 3, ["b"] = 4 };
            var progress = AchievementProgress.GetMaxedProgress(Factories, id => levels.TryGetValue(id, out var l) ? l : 0);
            Assert.AreEqual("1 of 3 maxed", progress.Label);
            Assert.AreEqual(1 / 3f, progress.Fraction, 1e-5);
        }

        [Test]
        public void Get_DispatchesByCondition() {
            var progress = AchievementProgress.Get(AchievementCondition.MaxAllFactories, Factories, _ => 5, 0, Tiers);
            Assert.AreEqual("3 of 3 maxed", progress.Label);
        }
    }
}
