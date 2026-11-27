using System;
using System.Collections.Generic;

namespace FattestInc.Progression.API {
    // Tier lookup and progress for the "Powering" ladder. Engine-free so it can be tested.
    public static class ProgressionMath {
        // Index of the highest tier whose threshold the income reaches; -1 if none.
        public static int GetCurrentTierIndex(IReadOnlyList<ulong> thresholds, double income) {
            var index = -1;
            for (var i = 0; i < thresholds.Count; i++) {
                if (income >= thresholds[i])
                    index = i;
            }
            return index;
        }

        // Progress toward 'to' on a log scale, starting at 'from' (the previous tier's threshold, or 1).
        // Tiers grow by 5-50x each, so a linear bar would sit near empty for most of the way.
        public static float GetLogProgress(double income, double from, double to) {
            from = Math.Max(from, 1);
            if (to <= from)
                return income >= to ? 1f : 0f;
            var value = (Math.Log(Math.Max(income, 1)) - Math.Log(from)) / (Math.Log(to) - Math.Log(from));
            return (float)Math.Clamp(value, 0, 1);
        }
    }
}
