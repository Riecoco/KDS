using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chapeau.ViewModels
{
    public class OrderItemSummary
    {
        public string? ItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice => Quantity * UnitPrice;
        public decimal VATRate { get; set; } 
    }
    
}