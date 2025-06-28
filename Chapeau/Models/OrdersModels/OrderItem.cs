using Chapeau.Enums;

namespace Chapeau.Models.OrdersModels
{
    public class OrderItem
    {
        public OrderItem(int orderedItemID, int orderID, int itemID, int quantity, PrepStatus status, DateTime createdAt, string? note, Course course)
        {
            OrderedItemID = orderedItemID;
            OrderID = orderID;
            ItemID = itemID;
            Quantity = quantity;
            Status = status;
            CreatedAt = createdAt;
            Note = note;
            Course = course;
        }
<<<<<<< Updated upstream

        public int OrderedItemID { get; set; }
=======
         public int OrderedItemID { get; set; }
>>>>>>> Stashed changes
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public int Quantity { get; set; }
        public PrepStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Note { get; set; }
        public MenuItem? MenuItem { get; set; }
        public Course Course { get; set; }
        public decimal TotalPrice => MenuItem.Price * Quantity;
<<<<<<< Updated upstream
=======
        public decimal Price { get; set; }
>>>>>>> Stashed changes
    }
}
