using Chapeau.Models.OrdersModels;
using Chapeau.Services.OrdersServices;
namespace Chapeau.ViewModels.OrdersViewModels
{
    public class OrdersNItemsViewModel
    {
        public OrdersNItemsViewModel(List<Orders>? orders, List<OrderedItemsDisplayViewModel>? orderedItems)
        {
            Orders = orders;
            OrderedItems = orderedItems;
        }

        public List<Orders>? Orders { get; set; }
        public List<OrderedItemsDisplayViewModel>? OrderedItems { get; set; }
    
    }
}
