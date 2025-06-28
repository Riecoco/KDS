
namespace Chapeau.Models.OrdersModels;

using Chapeau.Enums;

public class Order
{
    public Order(int orderID, int tableID, bool isCompleted, DateTime orderedAt)
    {
        OrderID = orderID;
        TableID = tableID;
        IsCompleted = isCompleted;
        OrderedAt = orderedAt;
    }

    public int OrderID { get; set; }
    public int TableID { get; set; }
    public DateTime OrderedAt { get; set; }
    public bool IsCompleted { get; set; }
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
            foreach (var item in Items)
            {
                if (item.MenuItem != null)
                {
                    amount += item.MenuItem.Price * item.Quantity;
                }
            }
            return amount;
        }
    }
    public List<OrderItem> Items { get; set; } = new List<OrderItem>();

}
