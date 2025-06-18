namespace Chapeau.Models.OrdersModels
{
    public class Order
    {
        public Order(int orderID, int tableID, DateTime orderedAt, bool isCompleted, string? feedback)
        {
            OrderID = orderID;
            TableID = tableID;
            OrderedAt = orderedAt;
            IsCompleted = isCompleted;
            Feedback = feedback;
        }

        public int OrderID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderedAt { get; set; }
        public bool IsCompleted { get; set; }
        public string? Feedback { get; set; }
        public string WaitingTime
        {
            get
            {
                TimeSpan waitingTime = OrderedAt - DateTime.Now;
                return waitingTime.ToString(@"hh\:mm\:ss");//converts timespan to hh:mm:ss format
            }
        }
        //I'm leaving these for Hana to figure out
        public decimal LowVAT { get; set; }
        public decimal HighVAT { get; set; }
        public decimal TotalAmount
        {
            get
            {
                decimal amount = 0;
                foreach(var item in Items)
                {
                    //calculate the totalprice of each item
                    if(item.MenuItem != null)
                    {
                        decimal totalPricePerItem = item.MenuItem.Price * item.Quantity;
                        //add the total price to amount
                        amount = amount + totalPricePerItem;
                    }
                }
                return amount;
            }
        }

        public List<OrderedItem> Items { get; set; } = new List<OrderedItem>();
    }
}
