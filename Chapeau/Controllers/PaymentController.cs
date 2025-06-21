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
        private readonly ISplitPaymentService _splitPaymentService;

        private static Dictionary<int, List<PaymentInfo>> _ongoingPayments = new();
        private static Dictionary<int, SplitPaymentViewModel> _paymentSetups = new();

        public PaymentController(IPaymentService paymentService, IOrdersService ordersService, ISplitPaymentService splitPaymentService)
        {
            _ordersService = ordersService;
            _paymentService = paymentService;
            _splitPaymentService = splitPaymentService;
        }

        //splits the bill equally among a specified number of people
        [HttpGet]
        public IActionResult SplitBill(int tableId, decimal totalAmount)
        {
            try
            {
                var (vatLow, vatHigh) = _paymentService.GetVATFromTableID(tableId);
                int people = 2; // the default number of people to split the bill

                var viewModel = new SplitPaymentViewModel
                {
                    TableID = tableId,
                    TotalAmount = totalAmount,
                    VATLow = vatLow,
                    VATHigh = vatHigh,
                    NumberOfPeople = people,
                    PersonPayments = _splitPaymentService.GenerateSplitPeople(totalAmount, 0, people)
                };
                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in SplitBill GET: {ex.Message}");
                TempData["Message"] = "Something went wrong while preparing the bill split. Please try again.";
                return RedirectToAction("ViewTableOrder", "Order", new { tableId = tableId });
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
                    return View(vm);
                }

                if (!_splitPaymentService.ValidateEqualSplit(vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip, out var errors))
                {
                    foreach (var e in errors)
                        ModelState.AddModelError("", e);

                    ViewBag.TotalPaid = totalPaid;
                    ViewBag.RequiredAmount = requiredAmount;
                    ViewBag.Tip = finalTip;
                    return View(vm);
                }
                var payments = _splitPaymentService.GenerateEqualSplitPayments(vm, finalTip);
                _paymentService.CreateAndFinishSplitPayment(payments);
                return View("PaymentConfirmation", payments);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in SplitBill POST: {ex.Message}");
                ModelState.AddModelError("", "Something went wrong while processing the payment. Please try again.");
                return View(vm);
            }
        }



        // It sets up the view model and prepares for the next steps.
        [HttpGet]
        public IActionResult SplitUnEqually(int tableId, decimal totalAmount, int numberOfPeople = 0, decimal? tipAmount = 0)
        {
            try
            {
                var (vatLow, vatHigh) = _paymentService.GetVATFromTableID(tableId);
                if (numberOfPeople == 0)
                {
                    var vm = _splitPaymentService.SetupSplit(tableId, totalAmount, vatLow, vatHigh);
                    return View("SplitUnEqually", vm);
                }
                var order = _ordersService.GetOrderSummary(tableId);

                _paymentSetups[tableId] = _splitPaymentService.SetupSplit(
                tableId,
                totalAmount,
                vatLow,
                vatHigh,
                numberOfPeople,
                tipAmount,
                order.OrderID
                );
                _ongoingPayments[tableId] = new List<PaymentInfo>();
                return RedirectToAction("PayNext", new { tableId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in SplitUnEqually GET: {ex.Message}");
                TempData["Message"] = "Something went wrong while preparing the split payment. Please try again.";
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
                    _paymentService.FinishPayment(payment);

                return RedirectToAction("PaymentConfirmation", new { tableId = vm.TableID });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in SplitUnEqually POST: {ex.Message}");
                ModelState.AddModelError("", "Something went wrong while processing the payments. Please try again.");
                return View("SplitUnEqually", vm);
            }
        }



        //This method handles the next payment, It retrieves the order summary, checks for ongoing payments, and prepares the view model.
        [HttpGet]
        public IActionResult PayNext(int tableId)
        {
            try
            {
                var summary = _ordersService.GetOrderSummary(tableId);
                if (summary == null || summary.Items == null || !summary.Items.Any())
                    return RedirectToAction("ViewTableOrder", "Order", new { tableId });

                if (!_ongoingPayments.ContainsKey(tableId))
                    _ongoingPayments[tableId] = new List<PaymentInfo>();

                var alreadyPaid = _splitPaymentService.GetAlreadyPaid(_ongoingPayments[tableId]);
                var setup = _paymentSetups[tableId];
                var remaining = setup.TotalWithTip - alreadyPaid;

                var vm = new SplitPaymentViewModel // make a new method to call this and makeit shorter, it shoud be a private method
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
                Console.WriteLine($"❌ Error in PayNext GET: {ex.Message}");
                TempData["Message"] = "Something went wrong while loading the next payment. Please try again.";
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
                Console.WriteLine($"❌ Error in PayNext POST: {ex.Message}");
                ModelState.AddModelError("", "Something went wrong while processing this payment. Please try again.");
                return View("SplitUnEqually", vm);
            }
        }

        // This method returns the validation view ,sets the remaining amount and total paid
        private IActionResult ReturnValidationView(SplitPaymentViewModel vm, decimal alreadyPaid, decimal remaining, string error)
        {
            try
            {
                ModelState.AddModelError("", error);
                ViewBag.Remaining = remaining;
                ViewBag.TotalPaid = alreadyPaid;
                ViewBag.ExpectedAmount = Math.Round(remaining, 2); // Round to 2 decimal places for display
                return View("SplitUnEqually", vm);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error in ReturnValidationView: {ex.Message}");
                TempData["Message"] = "An unexpected error occurred while showing the validation message.";
                return RedirectToAction("ViewTableOrder", "Order", new { tableId = vm.TableID });
            }
        }
    }
}