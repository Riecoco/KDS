using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.ViewModels
{
    public class TakeOrder
    {
        public List<Tables> Tables { get; set; } = new List<Tables>();

        public int? TableID { get; set; }


        public List<MenuItemModel> MenuItems { get; set; } = new List<MenuItemModel>();

        public List<OrderedItem> OrderItems { get; set; }

        public List<OrderedItem> OrderedItems { get; set; } = new List<OrderedItem>();

    }
}


