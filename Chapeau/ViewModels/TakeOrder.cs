using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.ViewModels
{
    public class TakeOrder
    {
        public List<Tables> Tables { get; set; } = new List<Tables>();

        public int? TableID { get; set; }

        public bool IsEdition { get; set; }

        public List<MenuItemModel> MenuItems { get; set; } = new List<MenuItemModel>();

        public int? SelectedCardID { get; set; }

        public Category? SelectedCategory { get; set; }

        public List<OrderedItem> OrderItems { get; set; }

        public string SuccessMessage { get; set; }

        public List<MenuFilterModel> MenuFilters { get; set; }
        public List<OrderedItem> OrderedItems { get; set; } = new List<OrderedItem>();

    }
}


