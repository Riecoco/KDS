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
        private readonly IOrderService _orderService;
        private readonly ISplitPaymentService _splitPaymentService;

        private static readonly Dictionary<int, List<PaymentInfo>> _ongoingPayments = new();
        private static readonly Dictionary<int, SplitPaymentViewModel> _paymentSetups = new();


        public PaymentController(IPaymentService paymentService, IOrderService orderService, ISplitPaymentService splitPaymentService)
        {
            _orderService = orderService;
            _paymentService = paymentService;
            _splitPaymentService = splitPaymentService;
        }
        [HttpPost]
        public IActionResult FinishPayment(PaymentInfo payment) // move it to the
        {
            try
            {
                var order = _orderService.GetOrderWithDetails(payment.TableID);

                if (!_orderService.IsValidOrder(order))
                    return RedirectToViewOrderWithError(payment.TableID, "❌ No active order found.");

                _paymentService.PrepareSinglePaymentInfo(payment, order);

                string? errorMessage;
                bool success = _paymentService.FinishPayment(payment, out errorMessage);

                if (success)
                {
                    TempData["Message"] = "✅ Payment completed and table marked as free.";
                    TempData["ShowPaymentModal"] = true;
                    return View("~/Views/Payment/PaymentConfirmation.cshtml", new List<PaymentInfo> { payment });
                }
                else
                {
                    TempData["Message"] = $"❌ Payment failed: {errorMessage}";
                    return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
                }
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"❌ Something went wrong while processing the payment: {ex.Message}";
                return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
            }
        }
        // Redirects to the ViewTableOrder action with an error message.
        private IActionResult RedirectToViewOrderWithError(int tableId, string message)
        {
            TempData["Message"] = message;
            return RedirectToAction("ViewTableOrder", new { tableId });
        }


        [HttpGet]
        public IActionResult SplitBill(int tableId)
        {
            try
            {
                var orderSummary = _orderService.GetOrderWithDetails(tableId);
                if (orderSummary == null)
                    return RedirectToAction("ViewTableOrder", "Order", new { tableId });

                int people = 2; // Default, can be changed by user
                var viewModel = _splitPaymentService.SetupSplit(
                    orderSummary.TableID,
                    orderSummary.TotalAmount,
                    orderSummary.LowVAT,
                    orderSummary.HighVAT,
                    people,
                    0,
                    orderSummary.OrderID
                );
                return View("SplitBill", viewModel);
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error preparing bill split: " + ex.Message;
                return RedirectToAction("ViewTableOrder", "Order", new { tableId });
            }
        }


        // This method validates the split, generates payments, and processes them.
        [HttpPost]
        public IActionResult SplitBill(SplitPaymentViewModel vm, string? action)
        {
            try
            {
                if (action == "Regenerate")
                {
                    vm.PersonPayments = _splitPaymentService.GenerateSplitPeople(vm.TotalAmount, vm.TipAmount, vm.NumberOfPeople);
                    return View("SplitBill", vm);
                }

                if (!_splitPaymentService.ValidateEqualSplit(vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip, out var errors))
                {
                    foreach (var e in errors)
                        ModelState.AddModelError("", e);

                    ViewBag.TotalPaid = totalPaid;
                    ViewBag.RequiredAmount = requiredAmount;
                    ViewBag.Tip = finalTip;
                    return View("SplitBill", vm);
                }

                var payments = _splitPaymentService.GenerateEqualSplitPayments(vm, finalTip);
                _paymentService.CreateAndFinishSplitPayment(payments);
                return View("PaymentConfirmation", payments);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error processing payment: " + ex.Message);
                return View("SplitBill", vm);
            }
        }


        [HttpGet]
        public IActionResult SplitUnEqually(int tableId, int numberOfPeople = 0, decimal? tipAmount = 0)
        {
            try
            {
                var orderSummary = _orderService.GetOrderWithDetails(tableId);
                if (orderSummary == null)
                    return RedirectToAction("ViewTableOrder", "Order", new { tableId });

                if (numberOfPeople == 0)
                {
                    var vm = _splitPaymentService.SetupSplit(
                        orderSummary.TableID,
                        orderSummary.TotalAmount,
                        orderSummary.LowVAT,
                        orderSummary.HighVAT,
                        0,
                        0,
                        orderSummary.OrderID
                    );
                    return View("SplitUnEqually", vm);
                }

                _paymentSetups[tableId] = _splitPaymentService.SetupSplit(
                    orderSummary.TableID,
                    orderSummary.TotalAmount,
                    orderSummary.LowVAT,
                    orderSummary.HighVAT,
                    numberOfPeople,
                    tipAmount,
                    orderSummary.OrderID
                );
                _ongoingPayments[tableId] = new List<PaymentInfo>();
                return RedirectToAction("PayNext", new { tableId });
            }
            catch (Exception ex)
            {
                TempData["Message"] = "Error preparing split payment: " + ex.Message;
                return RedirectToAction("ViewTableOrder", "Order", new { tableId });
            }
        }


        // It validates the input, generates payments, and processes them.
        [HttpPost]
        public IActionResult SplitUnEqually(SplitPaymentViewModel vm)
        {
            try
            {
                if (!_splitPaymentService.ValidateUnequalSplit(vm, out var error))
                {
                    ModelState.AddModelError("", error ?? "Invalid payment amount.");
                    return View("SplitUnEqually", vm);
                }

                var payments = _splitPaymentService.GenerateUnequalSplitPayments(vm);
                foreach (var payment in payments)
                {
                    string? errorMessage;
                    _paymentService.FinishPayment(payment, out errorMessage);
                }

                return View("PaymentConfirmation", payments); 
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error processing payments: " + ex.Message);
                return View("SplitUnEqually", vm);
            }
        }



        //This method handles the next payment, It retrieves the order summary, checks for ongoing payments, and prepares the view model.
        [HttpGet]
        public IActionResult PayNext(int tableId)
        {
            try
            {
                var orderSummary = _orderService.GetOrderWithDetails(tableId);
                if (orderSummary == null || orderSummary.Items == null || !orderSummary.Items.Any())
                    return RedirectToAction("ViewTableOrder", "Order", new { tableId });

                if (!_ongoingPayments.ContainsKey(tableId))
                    _ongoingPayments[tableId] = new List<PaymentInfo>();

                var alreadyPaid = _splitPaymentService.GetAlreadyPaid(_ongoingPayments[tableId]);
                var setup = _paymentSetups[tableId];
                var remaining = setup.TotalWithTip - alreadyPaid;

                var vm = new SplitPaymentViewModel
                {
                    TableID = tableId,
                    TotalAmount = setup.TotalAmount,
                    VATLow = setup.VATLow,
                    VATHigh = setup.VATHigh,
                    TipAmount = setup.TipAmount,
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
            catch (Exception ex)
            {
                TempData["Message"] = "Error loading next payment: " + ex.Message;
                return RedirectToAction("ViewTableOrder", "Order", new { tableId });
            }
        }


        // This method processes the next payment, validates the input, and updates the ongoing payments.
        [HttpPost]
        public IActionResult PayNext(SplitPaymentViewModel vm)
        {
            try
            {
                var setup = _paymentSetups[vm.TableID];
                var previousPayments = _ongoingPayments[vm.TableID];

                decimal alreadyPaid = _splitPaymentService.GetAlreadyPaid(previousPayments);
                decimal totalToPay = setup.TotalAmount + (setup.TipAmount ?? 0);
                decimal remaining = totalToPay - alreadyPaid;

                var person = _splitPaymentService.GetFirstPersonPayment(vm);

                string? error;
                if (person == null)
                {
                    error = "Invalid person input.";
                    ModelState.AddModelError("", error);
                    return ReturnValidationView(vm, alreadyPaid, remaining, error);
                }

                if (!_splitPaymentService.ValidateNextPersonPayment(person, remaining, out error))
                {
                    ModelState.AddModelError("", error ?? "Invalid person input.");
                    return ReturnValidationView(vm, alreadyPaid, remaining, error ?? "Invalid person input.");
                }

                int currentPerson = previousPayments.Count + 1;

                if (_splitPaymentService.IsLastPersonAndIncorrectAmount(currentPerson, setup.NumberOfPeople, person.Amount, remaining, out error) ||
                    _splitPaymentService.IsNotLastAndOverpaying(currentPerson, setup.NumberOfPeople, person.Amount, remaining, out error))
                    return ReturnValidationView(vm, alreadyPaid, remaining, error ?? "Incorrect amount input.");

                previousPayments.Add(_splitPaymentService.CreateNextPayment(person, setup, currentPerson));

                if (_splitPaymentService.GetAlreadyPaid(previousPayments) >= totalToPay)
                {
                    _paymentService.CreateAndFinishSplitPayment(previousPayments);
                    _paymentSetups.Remove(vm.TableID);
                    _ongoingPayments.Remove(vm.TableID);
                    return View("PaymentConfirmation", previousPayments);
                }

                return RedirectToAction("PayNext", new { tableId = vm.TableID });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error processing this payment: " + ex.Message);
                return View("SplitUnEqually", vm);
            }
        }

        private IActionResult ReturnValidationView(SplitPaymentViewModel vm, decimal alreadyPaid, decimal remaining, string error)
        {
            ModelState.AddModelError("", error);
            ViewBag.Remaining = remaining;
            ViewBag.TotalPaid = alreadyPaid;
            ViewBag.ExpectedAmount = Math.Round(remaining, 2);
            return View("SplitUnEqually", vm);
        }
    }
}