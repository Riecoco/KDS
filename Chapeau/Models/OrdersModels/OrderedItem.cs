namespace Chapeau.Models.OrdersModels
{
    public class OrderedItem
    {
        public int OrderedItemID;
        public int OrderID;
        public int ItemID;
        public PrepStatus Status;
        public DateTime CreatedAt;
        public int Quantity;

        public OrderedItem(int orderedItemID, int orderID, int itemID, PrepStatus status, DateTime createdAt, int quantity)
        {
            OrderedItemID = orderedItemID;
            OrderID = orderID;
            ItemID = itemID;
            CreatedAt = createdAt;
            Quantity = quantity;
            Status = status;
        }
    }
}
