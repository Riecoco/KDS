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
        private static Dictionary<int, List<PaymentInfo>> _ongoingPayments = new();
        private static Dictionary<int, SplitPaymentViewModel> _paymentSetups = new();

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
        public IActionResult SplitBill(SplitPaymentViewModel vm, string? action)
        {
            // ✅ If user clicks "Apply Number of People", regenerate person list
            if (action == "Regenerate")
            {
                decimal tip = vm.TipAmount ?? 0;
                decimal amountPerPerson = Math.Round((vm.TotalAmount + tip) / vm.NumberOfPeople, 2);
                vm.PersonPayments = new List<SplitPersonPayment>();
                for (int i = 0; i < vm.NumberOfPeople; i++)
                {
                    vm.PersonPayments.Add(new SplitPersonPayment
                    {
                        PersonNumber = i + 1,
                        Amount = amountPerPerson,
                        PaymentMethod = PaymentMethod.Cash
                    });
                }

                return View(vm); // Rerender the view with correct number of people
            }

            // ✅ Normal split payment submission
            decimal baseAmount = vm.TotalAmount;
            decimal inputTip = vm.TipAmount ?? 0;
            decimal requiredAmount = baseAmount + inputTip;
            decimal totalPaid = vm.PersonPayments.Sum(p => p.Amount);
            decimal autoTip = totalPaid - requiredAmount;

            // Validation: each person must pay at least the fair share
            for (int i = 0; i < vm.PersonPayments.Count; i++)
            {
                var person = vm.PersonPayments[i];
                decimal expectedMin = Math.Round(requiredAmount / vm.NumberOfPeople, 2);
                if (person.Amount < expectedMin)
                {
                    var shortfall = expectedMin - person.Amount;
                    ModelState.AddModelError($"PersonPayments[{i}].Amount",
                        $"Person {i + 1} must pay at least €{expectedMin:F2}. You entered €{person.Amount:F2}. Please add €{shortfall:F2} more.");
                }
            }

            if (totalPaid < requiredAmount)
            {
                ModelState.AddModelError("", $"Total paid (€{totalPaid:F2}) is less than the required amount (€{requiredAmount:F2}).");
            }

            // ✅ If validation fails, show the view again
            if (!ModelState.IsValid)
            {
                ViewBag.TotalPaid = totalPaid;
                ViewBag.RequiredAmount = requiredAmount;
                ViewBag.Tip = inputTip + (autoTip > 0 ? autoTip : 0);
                return View(vm);
            }

            // ✅ If valid, create and store all PaymentInfo objects
            List<PaymentInfo> allPayments = new();
            decimal finalTipPerPerson = (inputTip + (autoTip > 0 ? autoTip : 0)) / vm.PersonPayments.Count;

            foreach (var person in vm.PersonPayments)
            {
                var payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmountToPay = person.Amount,
                    TipAmount = finalTipPerPerson,
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod
                };

                allPayments.Add(payment);
            }

            // ✅ Save all to DB and show confirmation
            _paymentService.CreateAndFinishSplitPayment(allPayments);
            return View("PaymentConfirmation", allPayments);
        }

        [HttpGet]
        public IActionResult SplitUnEqually(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh, int numberOfPeople = 0, decimal? tipAmount = 0)
        {
            if (numberOfPeople == 0)
            {
                // ✅ Show the form to enter number of people and tip
                var summary = _ordersService.GetOrderSummary(tableId);
                var vm = new SplitPaymentViewModel
                {
                    TableID = tableId,
                    TotalAmount = totalAmount,
                    VATLow = vatLow,
                    VATHigh = vatHigh,
                    TipAmount = 0,
                    NumberOfPeople = 0
                };
                return View("SplitUnEqually", vm);
            }

            // ✅ After pressing Apply → store setup and go to person-by-person
            var order = _ordersService.GetOrderSummary(tableId);

            _paymentSetups[tableId] = new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = totalAmount,
                VATLow = vatLow,
                VATHigh = vatHigh,
                TipAmount = tipAmount ?? 0,
                NumberOfPeople = numberOfPeople,
                OrderID = order.OrderID
            };

            _ongoingPayments[tableId] = new List<PaymentInfo>();

            return RedirectToAction("PayNext", new { tableId });
        }

        [HttpPost]
        public IActionResult SplitUnEqually(SplitPaymentViewModel vm)
        {
            decimal totalEntered = vm.PersonPayments.Sum(p => p.Amount);

            if (totalEntered != vm.TotalAmount)
            {
                ModelState.AddModelError("", $"Total paid (€{totalEntered:F2}) must exactly match the total with tip (€{vm.TotalWithTip:F2}).");
                return View("SplitUnEqually", vm);
            }

            foreach (var person in vm.PersonPayments)
            {
                var payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmountToPay = person.Amount,
                    TipAmount = 0, // no tip here (unless you add support later)
                    PaymentDatetime = DateTime.Now,
                    VATLow = vm.VATLow * (person.Amount / vm.TotalAmount),
                    VATHigh = vm.VATHigh * (person.Amount / vm.TotalAmount),
                    Feedback = person.Feedback,
                    PaymentMethod = person.PaymentMethod,
                    OrderID = vm.OrderID // assuming you have this set in the view model
                };

                _paymentService.FinishPayment(payment);
            }

            return RedirectToAction("PaymentConfirmation", new { tableId = vm.TableID });
        }
        [HttpGet]
        public IActionResult PayNext(int tableId)
        {
            var summary = _ordersService.GetOrderSummary(tableId);
            if (summary == null || summary.Items == null || !summary.Items.Any())
                return RedirectToAction("ViewTableOrder", "Order", new { tableId });

            if (!_ongoingPayments.ContainsKey(tableId))
                _ongoingPayments[tableId] = new List<PaymentInfo>();

            var alreadyPaid = _ongoingPayments[tableId].Sum(p => p.TotalAmountToPay);
            var setup = _paymentSetups[tableId];
            var remaining = setup.TotalWithTip - alreadyPaid;


            var vm = new SplitPaymentViewModel
            {
                TableID = tableId,
                TotalAmount = setup.TotalAmount,
                VATLow = setup.VATLow,
                VATHigh = setup.VATHigh,
                TipAmount = setup.TipAmount, // ✅ Correct tip from saved setup
                OrderID = setup.OrderID,
                NumberOfPeople = setup.NumberOfPeople,
                PersonPayments = new List<SplitPersonPayment>
    {
        new SplitPersonPayment { PersonNumber = _ongoingPayments[tableId].Count + 1 }
    }
            };


            ViewBag.Remaining = remaining;
            ViewBag.TotalPaid = alreadyPaid;

            return View("SplitUnEqually", vm);
        }
        [HttpPost]
        public IActionResult PayNext(SplitPaymentViewModel vm)
        {
            if (!_ongoingPayments.ContainsKey(vm.TableID))
                _ongoingPayments[vm.TableID] = new List<PaymentInfo>();

            var previousPayments = _ongoingPayments[vm.TableID];
            decimal alreadyPaid = previousPayments.Sum(p => p.TotalAmountToPay);
            var setup = _paymentSetups[vm.TableID];
            decimal remaining = setup.TotalWithTip - alreadyPaid;

            var person = vm.PersonPayments.First();

            if (person.Amount <= 0)
            {
                ModelState.AddModelError("", "Amount must be greater than €0.");
            }
            else if (person.Amount > remaining)
            {
                ModelState.AddModelError("", $"This person is trying to overpay. Remaining: €{remaining:F2}");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Remaining = remaining;
                ViewBag.TotalPaid = alreadyPaid;
                return View("SplitUnEqually", vm);
            }

            var payment = new PaymentInfo
            {
                TableID = vm.TableID,
                TotalAmountToPay = person.Amount,
                TipAmount = setup.TipAmount / setup.NumberOfPeople, // Evenly distribute tip

                Feedback = person.Feedback,
                PaymentMethod = person.PaymentMethod,
                VATLow = vm.VATLow * (person.Amount / vm.TotalAmount),
                VATHigh = vm.VATHigh * (person.Amount / vm.TotalAmount),
                OrderID = vm.OrderID
            };

            previousPayments.Add(payment);
            alreadyPaid += person.Amount;

            // ✅ If done, finalize payment
            if (alreadyPaid >= setup.TotalWithTip)
            {
                _paymentService.CreateAndFinishSplitPayment(previousPayments);

                var result = previousPayments.ToList(); // Clone for the view
                _ongoingPayments.Remove(vm.TableID);
                _paymentSetups.Remove(vm.TableID);

                return View("PaymentConfirmation", result); // ✅ Pass payments directly
            }

            // ✅ Otherwise, go to next person
            return RedirectToAction("PayNext", new { tableId = vm.TableID });
        }


    }
}
