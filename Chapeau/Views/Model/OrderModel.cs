using Chapeau.Models.OrdersModels;
using Chapeau.Models;

namespace Chapeau.Views.Model
{
    public class OrderModel
    {
        
            public List<MenuItemCardViewModel> MenuItems { get; set; }
            public List<OrderedItem> OrderItems { get; set; } = new List<OrderedItem>();
            public int? SelectedCardID { get; set; }
            public Category? SelectedCategory { get; set; }
        

    }
}
