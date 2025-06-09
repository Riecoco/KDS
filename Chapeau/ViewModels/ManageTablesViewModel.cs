using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.ViewModels
{
    public class ManageTablesViewModel
    {
        public Dictionary<int, TableOrderStatus> TableOrderStatuses { get; set; } = new(); 
        public List<Tables> AvailableTables { get; set; } = new();
        public List<Tables> UnavailableTables { get; set; } = new();
        public Tables Table { get; set; }
    }
    public class TableOrderStatus //all this added for drink and food statuses:
    {
        public PrepStatus? DrinkStatus { get; set; }
        public PrepStatus? FoodStatus { get; set; }
        public bool HasDrinks { get; set; }
        public bool HasFood { get; set; }
    }
}
