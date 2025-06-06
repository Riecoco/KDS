namespace Chapeau.Models
{
    public class OrderedItem
    {
        public OrderedItem(int orederdItemID, int orderID, int itemID, PrepStatus prepStatus, DateTime cratedAt, int quantity)
        {
            OrderedItemID = orederdItemID;
            OrderID = orderID;
            ItemID = itemID;
            PrepStatus = prepStatus;
            CreatedAt = cratedAt;
            Quantity = quantity;
        }

        public int OrderedItemID { get; set; }
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public PrepStatus PrepStatus { get; set; }
        public DateTime CreatedAt { get; set; }

        public int Quantity { get; set; }

        public MenuItemModel Stock { get; set; }
        public MenuItemModel MenuItem { get; internal set; }

        public bool CanServe()
        {
            if(Stock.ItemID >=Quantity)
            {
                return false;
            }
            return true;
        }
        
    }
    public enum PrepStatus
    {

        Complete = 0,
        Uncomplete = 1


    }
}
