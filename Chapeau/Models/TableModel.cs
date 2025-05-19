namespace Chapeau.Models
{
    public class TableModel
    {
        public TableModel(int currentAmountPeople, int maxAmountPeople)
        {
            CurrentAmountPeople = currentAmountPeople;
            MaxAmountPeople = maxAmountPeople;
        }

        public TableModel(int tableID, int tableNr, Status status)
        {
            TableID = tableID;
            TableNr = tableNr;
            Status = status;
        }

        public int TableID { get; set; }
        public int TableNr { get; set; }
        public Status Status { get;set; }
        
        public int CurrentAmountPeople { get; set; }
        public int MaxAmountPeople { get; set; }

        public bool Cansit()
        {
            if (CurrentAmountPeople >=MaxAmountPeople)
            {
                return false;
            }
            return true;
        }

        public bool TableFull()
        {
            return CurrentAmountPeople >= MaxAmountPeople;
        }


    }

    public enum Status
    {
        Free = 0,
        Ocupided=1,
        Reserve = 2
    }
}
