using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;

namespace Chapeau.ViewModels
{
    public class OrderSummary
    {
        public int TableID { get; set; }
        public List<OrderItemSummary> Items { get; set; } = new List<OrderItemSummary>();
        public decimal TotalAmount => Items.Sum(i => i.TotalPrice);

        //extractig the VAT portion from a price that already includes VAT : since in the restuarats prices are inclusive of VAT
        // public decimal LowVAT =>
        // Items.Where(i => i.VATRate == 0.09m)
        //  .Sum(i => i.TotalPrice * (0.09m / 1.09m));

        // public decimal HighVAT =>
        // Items.Where(i => i.VATRate == 0.21m)
        //  .Sum(i => i.TotalPrice * (0.21m / 1.21m));
        public decimal LowVAT { get; set; }   
        public decimal HighVAT { get; set; }
        public PaymentInfo Payment { get; set; }
        public int OrderID { get; set; }

    }
}