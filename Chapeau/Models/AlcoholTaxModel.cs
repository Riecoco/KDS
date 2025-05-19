namespace Chapeau.Models
{
    public class AlcoholTaxModel
    {
        public AlcoholTaxModel(int isAlcoholic, decimal vatRate)
        {
            IsAlcoholic = isAlcoholic;
            VatRate = vatRate;
        }

        public int IsAlcoholic { set; get; }
        public decimal VatRate { get; set; }
    }

    
}
