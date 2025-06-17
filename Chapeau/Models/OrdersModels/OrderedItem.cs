using System.Text.Json.Serialization;
using Chapeau.Enums;

namespace Chapeau.Models.OrdersModels
{
    public class OrderedItem
    {
        public int OrderedItemID { get; set; }
        public int OrderID { get; set; }

        [JsonPropertyName("itemId")]
        public int ItemID { get; set; }
        public PrepStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public int Quantity { get; set; }
        [JsonPropertyName("note")]
        public string? Note { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("price")]
        public decimal Price { get; set; }
        public Models.MenuItemModel? MenuItem { get; set; }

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
        public OrderedItem() { }

        public string ItemIs(PrepStatus status)
        {
            //if the status of orderedItem (in question) matches given status
            if (this.Status == status)
            {
                return "btn-dark";
            }
            else return "btn-outline-dark";
        }

        public OrderedItem(int orderedItemID, int orderID, int itemID, PrepStatus status, DateTime createdAt, int quantity, string? note, string name, MenuItemModel? menuItem, int price)
        {
            OrderedItemID = orderedItemID;
            OrderID = orderID;
            ItemID = itemID;
            Status = status;
            CreatedAt = createdAt;
            Quantity = quantity;
            Note = note;
            Name = name;
            MenuItem = menuItem;
            Price = price;
        }

    }
}
