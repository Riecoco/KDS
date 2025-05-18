//using RestuarantOrderingSystem.Enums;
namespace Chapeau.Models
{
    using System.ComponentModel.DataAnnotations;
    public class Tables
    {
        public Tables() { }
        public Tables(int tableId, int tableNr, string status)
        {
            TableID = tableId;
            TableNr = tableNr;
            Status = status;
        }

        public int TableID { get; set; }
        [Required]
        [Range(1, 10, ErrorMessage = "Table number must be between 1 and 10.")]
        public int TableNr { get; set; }
        public string Status { get; set; }
    }
}
