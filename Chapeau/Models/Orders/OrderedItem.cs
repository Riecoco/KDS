namespace Chapeau.Models.Orders
{
    public class OrderedItem
    {
        public int OrderedItemID;
        public int OrderID;
        public int ItemID;
        public enum PrepStatus
        {
            Ordered,
            Preparing,
            Ready_to_serve
        }
        public DateTime CreatedAt;

        public OrderedItem(int orderedItemID, int orderID, int itemID, DateTime createdAt)
        {
            OrderedItemID = orderedItemID;
            OrderID = orderID;
            ItemID = itemID;
            CreatedAt = createdAt;
        }
    }
}
