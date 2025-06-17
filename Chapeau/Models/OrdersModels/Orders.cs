using Chapeau.Enums;
using System.Reflection.Metadata.Ecma335;

namespace Chapeau.Models.OrdersModels
{
    public class Orders
    {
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

        //Change the prepstatus of every item. "Flatten out" the dictionary first (put all the items in each category into 1 combined list).
        //Then check all the items in the list if they match the prepstatus
        public string AllAre(PrepStatus status)
        {
            if (CategorizedItems.SelectMany(c => c.Value).All(i => i.Status == status))
            {
                return "btn-primary";
            }
            else return "btn-outline-primary";
        }

        public string CategoryIs(Category category, PrepStatus status)
        {
            //if there is a list of items for that category and that list is not null and the statuses of the items in the list matches the prepstatus
            if (CategorizedItems.TryGetValue(category, out var items) && items != null && items.All(i => i.Status == status))
            {
                return "btn-primary";
            }
            else return "btn-outline-primary";
        }
    }
}
