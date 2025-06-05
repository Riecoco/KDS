using Chapeau.Models;

namespace Chapeau.ViewModels.OrdersViewModels
{
    public class OrderedItemsDisplayViewModel
    {
        public OrderedItemsDisplayViewModel(int orderedItemID, string name, int quantity, Models.OrdersModels.PrepStatus status)
        {
            Name = name;
            Quantity = quantity;
            Status = status;
            OrderedItemID = orderedItemID;
        }

        public string Name { get; set; } = "";
        public int Quantity { get; set; }

        public Models.OrdersModels.PrepStatus Status;

        public int OrderedItemID { get; set; }
    }
}
