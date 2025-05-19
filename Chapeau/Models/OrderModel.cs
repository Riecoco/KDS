namespace Chapeau.Models
{
    public class OrderModel
    {
        public OrderModel(int orderID, int tableID, string feedback, DateTime orderedAt, OrderedStatus orderSatus)
        {
            OrderID = orderID;
            TableID = tableID;
            Feedback = feedback;
            OrderedAt = orderedAt;
            OrderSatus = orderSatus;
        }

        public int OrderID { get; set; }
        public int TableID { get; set; }
        public string Feedback { get; set; }
        public DateTime OrderedAt { get; set; }
        public OrderedStatus OrderSatus { get; set; }

        public bool ReadyToServe()
        {
            if(OrderedStatus.Ordered == OrderSatus)
            {
                return false;
            }
            return true;
        }
    }

    public enum OrderedStatus
    {

        Ordered =1,
        Preparing = 2,
        Ready=3,


    }
}
