using FattestInc.Economy.API;
using FattestInc.Progression.API;
using NUnit.Framework;

namespace FattestInc.Tests {
    public class FactoryCardMathTests {
        [Test]
        [TestCase(100ul, 100ul, 5.0, 0L)]
        [TestCase(100ul, 0ul, 10.0, 10L)]
        [TestCase(100ul, 1ul, 10.0, 10L)]
        [TestCase(100ul, 50ul, 0.0, -1L)]
        public void SecondsToAfford(ulong cost, ulong current, double income, long expected) {
            Assert.AreEqual(expected, FactoryCardMath.GetSecondsToAfford(cost, current, income));
        }

        [Test]
        [TestCase(-1L, "")]
        [TestCase(43L, "in 43s")]
        [TestCase(60L, "in 1 min")]
        [TestCase(61L, "in 2 min")]
        [TestCase(3600L, "in 1 h")]
        public void FormatTimeToAfford(long seconds, string expected) {
            Assert.AreEqual(expected, FactoryCardMath.FormatTimeToAfford(seconds));
        }

        [Test]
        public void ValuePerSecond_DividesByDuration() {
            var factory = new FormulaFactory { factoryId = "a", maxLevel = 10, baseOutput = 6, durationSeconds = 2 };
            Assert.AreEqual(0, FactoryCardMath.GetValuePerSecond(factory, 0));
            Assert.AreEqual(factory.GetValueForLevel(3) / 2.0, FactoryCardMath.GetValuePerSecond(factory, 3));
        }

        [Test]
        public void UnlockProgress_UsesLeastCompleteCondition() {
            var rule = new UnlockingFactoriesData.UnlockingData { value = 1000, factory1Id = "a", factory1Level = 4 };
            var progress = UnlockConditions.GetProgress(rule, 750, 0, _ => 1);
            Assert.AreEqual(UnlockProgressKind.FactoryLevel, progress.Kind);
            Assert.AreEqual(0.25f, progress.Fraction, 1e-5);

            progress = UnlockConditions.GetProgress(rule, 500, 0, _ => 4);
            Assert.AreEqual(UnlockProgressKind.LifetimeEarned, progress.Kind);
            Assert.AreEqual(0.5f, progress.Fraction, 1e-5);
            Assert.AreEqual(1000, progress.Required);
        }

        [Test]
        public void UnlockProgress_ClampsAndHandlesMissingRule() {
            var rule = new UnlockingFactoriesData.UnlockingData { value = 100 };
            Assert.AreEqual(1f, UnlockConditions.GetProgress(rule, 500, 0, _ => 0).Fraction);
            Assert.AreEqual(1f, UnlockConditions.GetProgress(null, 0, 0, _ => 0).Fraction);
        }
    }
}
