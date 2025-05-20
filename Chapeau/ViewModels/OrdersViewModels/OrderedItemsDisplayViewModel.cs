using Chapeau.Models;

namespace Chapeau.ViewModels.OrdersViewModels
{
    public class OrderedItemsDisplayViewModel
    {
        public OrderedItemsDisplayViewModel(string name, int quantity, Models.OrdersModels.PrepStatus status)
        {
            Name = name;
            Quantity = quantity;
            Status = status;
        }

        public string Name { get; set; } = "";
        public int Quantity { get; set; }

        public Models.OrdersModels.PrepStatus Status;
    }
}
