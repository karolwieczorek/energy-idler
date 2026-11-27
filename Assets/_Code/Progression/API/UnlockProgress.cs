namespace FattestInc.Progression.API {
    public enum UnlockProgressKind { None, LifetimeEarned, PerSecond, FactoryLevel }

    public struct UnlockProgress {
        public float Fraction;
        public UnlockProgressKind Kind;
        public double Current;
        public double Required;
        // Set for FactoryLevel.
        public string FactoryId;
    }
}
