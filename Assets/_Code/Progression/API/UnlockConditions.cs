using System;

namespace FattestInc.Progression.API {
    // Shared by the game (UnlockingHelper) and EconomySimulator so both evaluate rules the same way.
    public static class UnlockConditions {
        public static bool AreMet(UnlockingFactoriesData.UnlockingData rule, ulong totalEarned, double amountPerSecond,
            Func<string, int> getFactoryLevel) {
            if (rule == null)
                return true;
            if (totalEarned < rule.value)
                return false;
            if (amountPerSecond < rule.valuePerSecond)
                return false;

            return IsFactoryRequirementMet(rule.factory1Id, rule.factory1Level, getFactoryLevel)
                && IsFactoryRequirementMet(rule.factory2Id, rule.factory2Level, getFactoryLevel)
                && IsFactoryRequirementMet(rule.factory3Id, rule.factory3Level, getFactoryLevel);
        }

        // Progress (0..1) toward the rule: the least-complete of its conditions.
        // 'current'/'required' describe that condition, for labels like "640M / 1.2G".
        public static UnlockProgress GetProgress(UnlockingFactoriesData.UnlockingData rule, ulong totalEarned,
            double amountPerSecond, Func<string, int> getFactoryLevel) {
            var progress = new UnlockProgress { Fraction = 1f, Kind = UnlockProgressKind.None };
            if (rule == null)
                return progress;

            if (rule.value > 0)
                Consider(UnlockProgressKind.LifetimeEarned, totalEarned, rule.value, null);
            if (rule.valuePerSecond > 0)
                Consider(UnlockProgressKind.PerSecond, amountPerSecond, rule.valuePerSecond, null);
            ConsiderFactory(rule.factory1Id, rule.factory1Level);
            ConsiderFactory(rule.factory2Id, rule.factory2Level);
            ConsiderFactory(rule.factory3Id, rule.factory3Level);
            return progress;

            void ConsiderFactory(string factoryId, int requiredLevel) {
                if (string.IsNullOrEmpty(factoryId) || requiredLevel <= 0)
                    return;
                Consider(UnlockProgressKind.FactoryLevel, getFactoryLevel(factoryId), requiredLevel, factoryId);
            }

            void Consider(UnlockProgressKind kind, double current, double required, string factoryId) {
                var fraction = (float)Math.Clamp(current / required, 0, 1);
                if (progress.Kind != UnlockProgressKind.None && fraction >= progress.Fraction)
                    return;
                progress = new UnlockProgress {
                    Fraction = fraction, Kind = kind, Current = current, Required = required, FactoryId = factoryId
                };
            }
        }

        static bool IsFactoryRequirementMet(string factoryId, int requiredLevel, Func<string, int> getFactoryLevel) {
            if (string.IsNullOrEmpty(factoryId) || requiredLevel <= 0)
                return true;
            return getFactoryLevel(factoryId) >= requiredLevel;
        }
    }
}
