namespace Chapeau.Models.OrdersModels
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderedAt { get; set; }
        public bool IsCompleted { get; set; }
        public string? Feedback { get; set; }
        public string WaitingTime { get
            {
                TimeSpan waitingTime = OrderedAt - DateTime.Now;
                return waitingTime.ToString(@"hh\:mm\:ss");//converts timespan to hh:mm:ss format
            } 
        }
        public List<OrderedItem> OrderedItems { get; set; } = new List<OrderedItem>();

        public Dictionary<Category, List<OrderedItem>> CategorizedItems = new();

        public Orders(int orderID, int tableID, bool isCompleted, DateTime orderedAt, string? feedback)
        {
            OrderID = orderID;
            TableID = tableID;
            IsCompleted = isCompleted;
            OrderedAt = orderedAt;
            Feedback = feedback;
        }

        public Orders() { }
    }
}
