namespace Chapeau.Models
{
        public class Tables
        {
            public int TableID { get; set; }
            public int TableNr { get; set; }
            public string Status { get; set; }
            public Tables(int tableId, int tableNr, string status)
            {
                TableID = tableId;
                TableNr = tableNr;
                Status = status;
            }
            public Tables() { }
        }
}

