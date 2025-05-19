using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.ViewModels;


namespace Chapeau.Services
{
    public class OrderService : IOrderService
    {
        private readonly IDbOrderRepository _IorderRepo;

        public OrderService(IDbOrderRepository IorderRepo)
        {
            _IorderRepo = IorderRepo;
        }

        public bool FinishOrder(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;
            return _IorderRepo.FinishOrder(payment);
        }

       
    }
}