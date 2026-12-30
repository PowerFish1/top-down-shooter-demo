namespace Powerfish.ItemSystem.Items
{
    public class MermaidDream_Dependency : ItemDependency<MermaidDream_Data>
    {
        protected override void SetDependency()
        {
            Dependency = typeof(MermaidDream_Item);
        }
    }
}
