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
            decimal totalPaid = vm.PersonPayments.Sum(p => p.Amount);
            decimal requiredAmount = vm.TotalAmount;
            decimal tip = totalPaid - requiredAmount;


            for (int i = 0; i < vm.PersonPayments.Count; i++)
            {
                var person = vm.PersonPayments[i];
                if (person.Amount < vm.AmountPerPerson)
                {
                    var shortfall = vm.AmountPerPerson - person.Amount;
                    ModelState.AddModelError($"PersonPayments[{i}].Amount",
                        $"Person {i + 1} must pay at least €{vm.AmountPerPerson:F2}. You entered €{person.Amount:F2}. Please add €{shortfall:F2} more.");
                }
            }
            if (totalPaid < requiredAmount)
            {
                ModelState.AddModelError("", $"Total paid (€{totalPaid}) is less than the total amount due (€{requiredAmount}).");
            }
            ViewBag.TotalPaid = totalPaid;
            ViewBag.RequiredAmount = requiredAmount;
            ViewBag.Tip = tip > 0 ? tip : 0;

            if (!ModelState.IsValid)
            {
                return View(vm);
            }



            foreach (var person in vm.PersonPayments)
            {
                var payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmount = person.Amount,
                    TipAmount = tip / vm.PersonPayments.Count,  // Split tip evenly
                    PaymentDatetime = DateTime.Now,
                    VATLow = vm.VATLow * (person.Amount / totalPaid),
                    VATHigh = vm.VATHigh * (person.Amount / totalPaid),
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod
                };

                _paymentService.FinishPayment(payment);
            }

            return RedirectToAction("SplitConfirmation");
        }
    }
}

