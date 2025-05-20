using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chapeau.Models
{
    public class PaymentInfo
    {
        public int BillID { get; set; }
        public decimal? TipAmount { get; set; }
        public string PaymentMethod { get; set; }
        public DateTime PaymentDatetime { get; set; } = DateTime.Now;

        public decimal TotalAmount { get; set; }
        public decimal VATLow { get; set; }
        public decimal VATHigh { get; set; }
        public string? Feedback { get; set; }
        public int TableID { get; set; }
        
//creates an instance of PaymentInfo during form submission (model binding)
        public PaymentInfo() { }

        public PaymentInfo(int billID, decimal? tipAmount, string paymentMethod, DateTime paymentDatetime, decimal totalAmount, decimal vatLow, decimal vatHigh, string feedback)
        {
            BillID = billID;
            TipAmount = tipAmount;
            PaymentMethod = paymentMethod;
            PaymentDatetime = paymentDatetime;
            TotalAmount = totalAmount;
            VATLow = vatLow;
            VATHigh = vatHigh;
            Feedback = feedback;
        }
    }
}

    