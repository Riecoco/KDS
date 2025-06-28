using Chapeau.Models;

namespace Chapeau.ViewModels
{
    public class SplitPaymentViewModel
    {
        public int TableID { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal VATLow { get; set; }
        public decimal VATHigh { get; set; }
        public decimal? TipAmount { get; set; }
        public int NumberOfPeople { get; set; }

        public int OrderID { get; set; }

        public List<SplitPersonPayment> PersonPayments { get; set; } = new();
        public decimal TotalWithTip => TotalAmount + (TipAmount ?? 0);
        public decimal AmountPerPerson => Math.Round(TotalWithTip / NumberOfPeople, 2);
    }

    public class SplitPersonPayment
    {
        public int PersonNumber { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod PaymentMethod { get; set; }
        public string? Feedback { get; set; }
       
        
    }
}