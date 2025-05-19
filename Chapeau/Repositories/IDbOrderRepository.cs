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
        bool FinishOrder(PaymentInfo payment);
        OrderSummary GetOrderSummary(int tableId);
       
    }
}