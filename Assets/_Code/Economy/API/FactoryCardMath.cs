using System;
using Hypnagogia.Utils;

namespace FattestInc.Economy.API {
    // Numbers shown on a generator card. Engine-free so it can be tested.
    public static class FactoryCardMath {
        public static double GetValuePerSecond(IFactoryData factoryData, int level) {
            if (level <= 0)
                return 0;
            var duration = factoryData.GetDurationForLevel(level);
            var value = factoryData.GetValueForLevel(level);
            return duration > 0 ? value / (double)duration : value;
        }

        public static string FormatPerSecond(double valuePerSecond) {
            if (valuePerSecond < 10 && valuePerSecond % 1 > 0)
                return valuePerSecond.ToString("0.#");
            return NumbersFormattingUtil.FormatNumber((ulong)Math.Round(valuePerSecond));
        }

        // Whole seconds until 'cost' is affordable at the current income; -1 if it never will be.
        public static long GetSecondsToAfford(ulong cost, ulong currentAmount, double incomePerSecond) {
            if (currentAmount >= cost)
                return 0;
            if (incomePerSecond <= 0)
                return -1;
            return (long)Math.Ceiling((cost - currentAmount) / incomePerSecond);
        }

        // "in 43s", "in 5 min", "in 2 h"; empty when it can't be afforded by waiting.
        public static string FormatTimeToAfford(long seconds) {
            if (seconds < 0)
                return "";
            if (seconds < 60)
                return $"in {seconds}s";
            if (seconds < 3600)
                return $"in {(seconds + 59) / 60} min";
            return $"in {(seconds + 3599) / 3600} h";
        }
    }
}
