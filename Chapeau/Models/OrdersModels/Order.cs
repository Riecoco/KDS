using Chapeau.Enums;

namespace Chapeau.Models.OrdersModels
{
    public class Order
    {
        public Order(int orderID, int tableID, bool isCompleted, DateTime orderedAt, string? feedback)
        {
            OrderID = orderID;
            TableID = tableID;
            IsCompleted = isCompleted;
            OrderedAt = orderedAt;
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
                return waitingTime.ToString(@"hh\:mm\:ss");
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
                    //add the total price to amount
                    amount = amount + item.TotalPrice;
                }
                return amount;
            }
        }

        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
