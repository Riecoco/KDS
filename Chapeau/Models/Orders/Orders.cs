namespace Chapeau.Models.Orders
{
    public class Orders
    {
        public int OrderID;
        public int TableID;
        public DateTime OrderedAt;
        public enum OrderStatus
        {
            Uncompleted, Completed
        }
        public string? Feedback;

        public Orders(int orderID, int tableID, DateTime orderedAt, string? feedback)
        {
            OrderID = orderID;
            TableID = tableID;
            OrderedAt = orderedAt;
            Feedback = feedback;
        }
    }
}
