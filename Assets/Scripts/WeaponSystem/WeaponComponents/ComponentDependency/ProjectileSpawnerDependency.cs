namespace Powerfish.WeaponSystem.WeaponComponents
{
    public class ProjectileSpawnerDependency : ComponentDependency<ProjectileSpawnerData>
    {
        protected override void SetDependency()
        {
            Dependency = typeof(ProjectileSpawner);
        }
    }
}
