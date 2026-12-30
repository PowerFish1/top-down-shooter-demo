namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class DamageDependency : ComponentDependency<DamageData>
    {
        protected override void SetDependency()
        {
            Dependency = typeof(Damage);
        }
    }
}
