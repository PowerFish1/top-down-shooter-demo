namespace Powerfish.ItemSystem.Items
{
    public class SoulThief_Dependency : ItemDependency<SoulThief_Data>
    {
        protected override void SetDependency()
        {
            Dependency = typeof(SoulThief_Item);
        }
    }
}
