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
        public PaymentMethod PaymentMethod { get; set; } // Enum
        public DateTime PaymentDatetime { get; set; } = DateTime.Now;

        public decimal TotalAmountToPay { get; set; }
        public decimal VATLow { get; set; }
        public decimal VATHigh { get; set; }
        public string? Feedback { get; set; }
        public int TableID { get; set; }
        public int OrderID { get; set; }

        //creates an instance of PaymentInfo during form submission (model binding)
        public PaymentInfo() { }

        public PaymentInfo(
           int tableID,
           decimal totalAmountToPay,
           decimal? tipAmount,
           DateTime paymentDatetime,
           decimal vatLow,
           decimal vatHigh,
           string? feedback,
           int orderID
           )
        {
            TableID = tableID;
            TotalAmountToPay = totalAmountToPay;
            TipAmount = tipAmount;
            PaymentDatetime = paymentDatetime;
            VATLow = vatLow;
            VATHigh = vatHigh;
            Feedback = feedback;
            OrderID = orderID;
        }
    }
}

