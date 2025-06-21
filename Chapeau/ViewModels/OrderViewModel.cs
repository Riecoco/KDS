using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
namespace Chapeau.ViewModels
{
    public class OrderViewModel
    {
        public OrderViewModel(List<Order> orders)
        {
            Orders = orders;
        }

        public List<Order> Orders { get; set; } = new();

        //the only reason for grouping by course is purely for display sake. All operations will be done on order.Items. 
        public Dictionary<Course, List<OrderItem>> GetItemsByCourse(Order order)
        {
            return order.Items
                .GroupBy(i => i.Course)
                .ToDictionary(g => g.Key, g => g.ToList());
        }

        //public string AllItemsAre()
        //{

        //}

        //public string CourseIs()
        //{

        //}

        //public string ItemIs()
        //{

        //}
        
    }
}
