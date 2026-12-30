namespace Powerfish.ClassSystem.Effects
{
    public class BrawlerEffectDependency : EffectDependency<BrawlerEffectThresholdData>
    {
        protected override void SetEffectDependency()
        {
            Dependency = typeof(BrawlerEffect);
        }
    }
}
