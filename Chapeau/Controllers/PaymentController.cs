using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Services;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Services.OrdersServices;


namespace Chapeau.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrdersService _ordersService;

        public PaymentController(IPaymentService paymentService, IOrdersService ordersService)
        {
            _ordersService = ordersService;
            _paymentService = paymentService;
        }
        [HttpGet]
        public IActionResult SplitBill(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh)
        {
            int people = 2;

            var viewModel = new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = totalAmount,
                VATLow = vatLow,
                VATHigh = vatHigh,
                NumberOfPeople = people
            };

            for (int i = 0; i < people; i++)
            {
                viewModel.PersonPayments.Add(new SplitPersonPayment
                {
                    PersonNumber = i + 1,
                    Amount = Math.Round(totalAmount / people, 2),
                    PaymentMethod = PaymentMethod.Cash
                });
            }

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult SplitBill(SplitPaymentViewModel vm)
        {
            decimal baseAmount = vm.TotalAmount;
            decimal inputTip = vm.TipAmount ?? 0;
            decimal requiredAmount = baseAmount + inputTip;
            decimal totalPaid = vm.PersonPayments.Sum(p => p.Amount);
            decimal autoTip = totalPaid - requiredAmount;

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

            if (!ModelState.IsValid)
            {
                ViewBag.TotalPaid = totalPaid;
                ViewBag.RequiredAmount = requiredAmount;
                ViewBag.Tip = inputTip + (autoTip > 0 ? autoTip : 0); // ✅ FIXED
                return View(vm);
            }

            PaymentInfo lastPayment = null;
            decimal finalTipPerPerson = (inputTip + (autoTip > 0 ? autoTip : 0)) / vm.PersonPayments.Count;

            foreach (var person in vm.PersonPayments)
            {
                var payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmount = person.Amount,
                    TipAmount = finalTipPerPerson,
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod
                };

                _paymentService.CreateAndFinishPayment(payment);
                lastPayment = payment;
            }

            return View("SplitConfirmation", lastPayment);
        }

    }
}