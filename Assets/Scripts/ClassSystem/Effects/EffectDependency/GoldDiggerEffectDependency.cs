namespace Powerfish.ClassSystem.Effects
{
    public class GoldDiggerEffectDependency : EffectDependency<GoldDiggerThresholdData>
    {
        protected override void SetEffectDependency()
        {
            Dependency = typeof(GoldDiggerEffect);
        }
    }
}
