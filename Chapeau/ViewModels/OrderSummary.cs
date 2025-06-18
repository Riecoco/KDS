using Chapeau.Models;

namespace Chapeau.ViewModels
{
    public class OrderSummary
    {
        public int TableID { get; set; }
        public List<OrderItemSummary> Items { get; set; } = new List<OrderItemSummary>();
        public decimal TotalAmount
        {
            get
            {
                decimal total = 0;
                foreach (var item in Items)
                {
                    total += item.TotalPrice;
                }
                return total; 
            }
        }
        public decimal LowVAT { get; set; }
        public decimal HighVAT { get; set; }
        public PaymentInfo Payment { get; set; }
        public int OrderID { get; set; }

    }
}