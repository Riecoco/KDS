using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Services;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpGet]
        public IActionResult SplitBill(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh)
        {
            var viewModel = new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = totalAmount,
                VATLow = vatLow,
                VATHigh = vatHigh,
                NumberOfPeople = 2 // default, can be changed by user
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SplitBill(SplitPaymentViewModel vm)
        {
            if (!ModelState.IsValid || vm.PersonPayments.Count != vm.NumberOfPeople)
            {
                ModelState.AddModelError("", "Each person must have a payment method and feedback.");
                return View(vm);
            }

            foreach (var person in vm.PersonPayments)
            {
                var payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmount = vm.AmountPerPerson,
                    TipAmount = (vm.TipAmount ?? 0) / vm.NumberOfPeople,
                    PaymentDatetime = DateTime.Now,
                    VATLow = vm.VATLow / vm.NumberOfPeople,
                    VATHigh = vm.VATHigh / vm.NumberOfPeople,
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod 
                };

                _paymentService.FinishPayment(payment);
            }

            return RedirectToAction("SplitConfirmation");
        }

        public IActionResult SplitConfirmation()
        {
            return View();
        }
    }
}