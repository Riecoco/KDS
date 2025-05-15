namespace Chapeau.Models.OrdersModels
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderedAt { get; set; }
        public OrderStatus Status { get; }
        public string? Feedback { get; set; }
        public string WaitingTime { get
            {
                TimeSpan waitingTime = OrderedAt - DateTime.Now;
                return waitingTime.ToString(@"hh\:mm\:ss");//converts timespan to hh:mm:ss format
            } 
        }

        public Orders(int orderID, int tableID, OrderStatus status, DateTime orderedAt, string? feedback)
        {
            OrderID = orderID;
            TableID = tableID;
            Status = status;
            OrderedAt = orderedAt;
            Feedback = feedback;
        }
    }
}
