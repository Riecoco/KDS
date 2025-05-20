using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.ViewModels;


namespace Chapeau.Repositories.Payment_and_Bill_Repo
{
    public interface IDbOrderRepository
    {
        OrderSummary GetOrderSummary(int tableId);
    }
}