using System;
using System.Collections.Generic;
using System.Linq;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using Chapeau.ViewModels;

namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;
        private readonly IDbOrderRepository _orderRepo;

        public PaymentService(IPaymentRepository paymentRepo, IDbOrderRepository orderRepo)
        {
            _paymentRepo = paymentRepo;
            _orderRepo = orderRepo;
        }

        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;
            return _paymentRepo.FinishPayment(payment);
        }

        public OrderSummary GetOrderSummary(int tableId)
        {
            return _orderRepo.GetOrderSummary(tableId);
        }
    }
}
