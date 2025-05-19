using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.ViewModels;

namespace Chapeau.Repositories
{
    public interface IDbOrderRepository
    {
        bool FinishPayment(PaymentInfo payment);
        OrderSummary GetOrderSummary(int tableId);
       
    }
}