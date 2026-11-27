using FattestInc.Progression.API;
using NUnit.Framework;

namespace FattestInc.Tests {
    public class ProgressionMathTests {
        static readonly ulong[] Thresholds = { 200, 1_000, 10_000 };

        [Test]
        [TestCase(0.0, -1)]
        [TestCase(199.0, -1)]
        [TestCase(200.0, 0)]
        [TestCase(9_999.0, 1)]
        [TestCase(1e9, 2)]
        public void CurrentTierIndex(double income, int expected) {
            Assert.AreEqual(expected, ProgressionMath.GetCurrentTierIndex(Thresholds, income));
        }

        [Test]
        public void LogProgress_StartsAtPreviousTier() {
            Assert.AreEqual(0f, ProgressionMath.GetLogProgress(1_000, 1_000, 10_000), 1e-5);
            Assert.AreEqual(0.5f, ProgressionMath.GetLogProgress(System.Math.Sqrt(1_000 * 10_000), 1_000, 10_000), 1e-4);
            Assert.AreEqual(1f, ProgressionMath.GetLogProgress(10_000, 1_000, 10_000), 1e-5);
        }

        [Test]
        public void LogProgress_ClampsAndHandlesNoPreviousTier() {
            Assert.AreEqual(0f, ProgressionMath.GetLogProgress(0, 0, 200));
            Assert.AreEqual(1f, ProgressionMath.GetLogProgress(1e6, 1_000, 10_000));
            Assert.AreEqual(0.5f, ProgressionMath.GetLogProgress(System.Math.Sqrt(200), 0, 200), 1e-4);
        }

        [Test]
        public void LogProgress_SameThresholds() {
            Assert.AreEqual(1f, ProgressionMath.GetLogProgress(500, 500, 500));
            Assert.AreEqual(0f, ProgressionMath.GetLogProgress(499, 500, 500));
        }
    }
}
