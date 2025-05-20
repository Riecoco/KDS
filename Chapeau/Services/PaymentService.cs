using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using Chapeau.ViewModels;


namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentService(IPaymentRepository orderRepo)
        {
            _paymentRepo = orderRepo;
        }

        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;
            return _paymentRepo.FinishPayment(payment);
        }

        public OrderSummary? GetOrderSummary(int tableId)
        {
            return new OrderSummary
            {
                TableID = tableId,
                Items = new List<OrderItemSummary>()
            };

        }
    }
}