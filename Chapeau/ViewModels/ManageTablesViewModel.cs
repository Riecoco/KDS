using Chapeau.Models;

namespace Chapeau.ViewModels
{
    public class ManageTablesViewModel
    {
        public List<Tables> AvailableTables { get; set; } = new();
        public List<Tables> UnavailableTables { get; set; } = new();
        public Tables Table { get; set; }

        
    }
}
