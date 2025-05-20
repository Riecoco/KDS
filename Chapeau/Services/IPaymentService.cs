using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.ViewModels;

namespace Chapeau.Services
{
    public interface IPaymentService
    {
        public OrderSummary GetOrderSummary(int tableId);
        bool FinishPayment(PaymentInfo payment);

    }
}