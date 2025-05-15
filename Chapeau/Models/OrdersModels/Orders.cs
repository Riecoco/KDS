namespace Chapeau.Models.OrdersModels
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int TableID { get; set; }
        public DateTime OrderedAt { get; set; }
        public OrderStatus Status { get; }
        public string? Feedback { get; set; }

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
