namespace Chapeau.Models
{
    public class DrinkDetailsModel
    {
        public DrinkDetailsModel(int itemID, int servtypeID, int isAcoholic)
        {
            ItemID = itemID;
            ServtypeID = servtypeID;
            IsAlcoholic = isAcoholic;
        }

        public int ItemID { get; set; }
        public int ServtypeID { get; set; }
        public int IsAlcoholic { get; set; }


       
    }
}
