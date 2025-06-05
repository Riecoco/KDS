using Chapeau.Models;
using Chapeau.Models.OrdersModels;
namespace Chapeau.ViewModels.OrdersViewModels
{
    public class OrdersNItemsViewModel
    {
        public OrdersNItemsViewModel(List<Orders>? orders)
        {
            Orders = orders;
        }

        public List<Orders>? Orders { get; set; }
    }
}
