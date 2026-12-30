namespace Powerfish.ItemSystem.Items
{
    public class BraveHeart_Dependency : ItemDependency<BraveHeart_Data>
    {
        protected override void SetDependency()
        {
            Dependency = typeof(BraveHeart_Item);
        }
    }
}
