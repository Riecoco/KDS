using Microsoft.AspNetCore.Http.HttpResults;

namespace Chapeau.Models.OrdersModels
{
    public class OrderedItem
    {
        public int OrderedItemID { get; set; }
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public PrepStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Quantity { get; set; }
        public string? Note { get; set; }
        public List<Models.MenuItemModel> MenuItems { get; set; } = new();

        public OrderedItem(int orderedItemID, int orderID, int itemID, int quantity, PrepStatus status, DateTime createdAt, string? note)
        {
            OrderedItemID = orderedItemID;
            OrderID = orderID;
            ItemID = itemID;
            CreatedAt = createdAt;
            Quantity = quantity;
            Status = status;
            Note = note;
        }
    }
}
