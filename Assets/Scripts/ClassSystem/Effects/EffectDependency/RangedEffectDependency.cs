using System;

namespace Powerfish.ClassSystem.Effects
{
    public class RangedEffectDependency : EffectDependency<RangedThresholdData>
    {
        protected override void SetEffectDependency()
        {
            Dependency = typeof(RangedClassEffect);
        }
    }
}
