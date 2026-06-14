namespace PrototypingAndTestingRotoDST.Domain.Entities.Warehouse
{
    public class BoxItem
    {
        public int BoxId { get; set; }
        public Box Box { get; set; }

        public int ItemId { get; set; }
        public Item Item { get; set; }
    }
}
