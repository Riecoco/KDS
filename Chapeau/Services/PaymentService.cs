using System;
using System.Collections.Generic;
using System.Linq;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Repositories.Payment_and_Bill_Repo;
using Chapeau.ViewModels;
using Chapeau.Services.OrdersServices; 

namespace Chapeau.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepo;

        public PaymentService(IPaymentRepository paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        public bool FinishPayment(PaymentInfo payment)
        {
            payment.PaymentDatetime = DateTime.Now;
            return _paymentRepo.FinishPayment(payment);
        }
    }
}