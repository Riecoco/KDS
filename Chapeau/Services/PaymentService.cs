using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.ViewModels;


namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IDbOrderRepository _orderRepo;

        public PaymentService(IDbOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;
            return _orderRepo.FinishPayment(payment);
        }
    }
}