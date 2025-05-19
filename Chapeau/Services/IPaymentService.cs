using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;

namespace Chapeau.Services
{
    public interface IPaymentService
    {
        bool FinishPayment(PaymentInfo payment);
    }
}