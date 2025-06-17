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
        public IActionResult SplitBill(int tableId, decimal totalAmount)
            {
             var (vatLow, vatHigh) = _paymentService.GetVATFromTableID(tableId);

            int people = 2; // its the default value for the number of people can be changed later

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
            if (action == "Regenerate")
                return RegenerateSplitPeople(vm);

            if (!ValidateEqualSplit(vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip))
                return ViewWithValidation(vm, totalPaid, requiredAmount, finalTip);

            var payments = GenerateEqualSplitPayments(vm, finalTip);
            _paymentService.CreateAndFinishSplitPayment(payments);

            return View("PaymentConfirmation", payments);
        }

        [HttpGet]
        public IActionResult SplitUnEqually(int tableId, decimal totalAmount, int numberOfPeople = 0, decimal? tipAmount = 0)
        {
            var (vatLow, vatHigh) = _paymentService.GetVATFromTableID(tableId);
            return numberOfPeople == 0
                ? ShowInitialUnEqualForm(tableId, totalAmount, vatLow, vatHigh)
                : SetupUnEqualPayment(tableId, totalAmount, numberOfPeople, tipAmount);
        }


        [HttpPost]
        public IActionResult SplitUnEqually(SplitPaymentViewModel vm)
        {
            if (!ValidateUnequalSplit(vm))
                return View("SplitUnEqually", vm);

            var payments = GenerateUnequalSplitPayments(vm);
            foreach (var payment in payments)
                _paymentService.FinishPayment(payment);

            return RedirectToAction("PaymentConfirmation", new { tableId = vm.TableID });
        }

        // It goes through each PaymentInfo object 'p' in _ongoingPayments[tableId]
        // and adds up their 'TotalAmountToPay' values.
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
            var setup = _paymentSetups[vm.TableID];
            var previousPayments = _ongoingPayments[vm.TableID];

            decimal alreadyPaid = GetAlreadyPaid(previousPayments);
            decimal totalToPay = setup.TotalAmount + (setup.TipAmount ?? 0);
            decimal remaining = totalToPay - alreadyPaid;

            var person = GetFirstPersonPayment(vm);
            if (person == null || !ValidateNextPersonPayment(person, remaining))
                return ReturnValidationView(vm, alreadyPaid, remaining);

            int currentPerson = previousPayments.Count + 1;

            if (IsLastPersonAndIncorrectAmount(currentPerson, setup.NumberOfPeople, person.Amount, remaining) ||
                IsNotLastAndOverpaying(currentPerson, setup.NumberOfPeople, person.Amount, remaining))
                return ReturnValidationView(vm, alreadyPaid, remaining);

            var payment = CreateNextPayment(person, vm, setup);
            previousPayments.Add(payment);
            alreadyPaid += person.Amount;

            if (alreadyPaid >= totalToPay)
                return CompletePaymentAndReturn(vm.TableID, previousPayments);

            return RedirectToAction("PayNext", new { tableId = vm.TableID });
        }


        private IActionResult RegenerateSplitPeople(SplitPaymentViewModel vm)
        {
            decimal tip = vm.TipAmount ?? 0;
            decimal amountPerPerson = Math.Round((vm.TotalAmount + tip) / vm.NumberOfPeople, 2);
            vm.PersonPayments = Enumerable.Range(1, vm.NumberOfPeople)
                .Select(i => new SplitPersonPayment
                {
                    PersonNumber = i,
                    Amount = amountPerPerson,
                    PaymentMethod = PaymentMethod.Cash
                }).ToList();

            return View(vm);
        }


        private bool ValidateEqualSplit(SplitPaymentViewModel vm, out decimal totalPaid, out decimal requiredAmount, out decimal finalTip)
        {
            decimal tip = vm.TipAmount ?? 0;
            requiredAmount = vm.TotalAmount + tip;
            totalPaid = vm.PersonPayments.Sum(p => p.Amount);
            decimal autoTip = totalPaid - requiredAmount;
            finalTip = tip + (autoTip > 0 ? autoTip : 0);

            for (int i = 0; i < vm.PersonPayments.Count; i++)
            {
                var person = vm.PersonPayments[i];
                decimal expectedMin = Math.Round(requiredAmount / vm.NumberOfPeople, 2);
                if (person.Amount < expectedMin)
                {
                    decimal shortfall = expectedMin - person.Amount;
                    ModelState.AddModelError($"PersonPayments[{i}].Amount",
                        $"Person {i + 1} must pay at least €{expectedMin:F2}. You entered €{person.Amount:F2}. Please add €{shortfall:F2} more.");
                }
            }

            if (totalPaid < requiredAmount)
            {
                ModelState.AddModelError("", $"Total paid (€{totalPaid:F2}) is less than the required amount (€{requiredAmount:F2}).");
            }

            return ModelState.IsValid;
        }

        private IActionResult ViewWithValidation(SplitPaymentViewModel vm, decimal totalPaid, decimal requiredAmount, decimal finalTip)
        {
            ViewBag.TotalPaid = totalPaid;
            ViewBag.RequiredAmount = requiredAmount;
            ViewBag.Tip = finalTip;
            return View(vm);
        }

        private List<PaymentInfo> GenerateEqualSplitPayments(SplitPaymentViewModel vm, decimal finalTip)
        {
            decimal tip = vm.TipAmount ?? 0;
            decimal requiredPerPerson = (vm.TotalAmount + tip) / vm.NumberOfPeople;
            decimal sharedTipPerPerson = tip / vm.NumberOfPeople;

            List<PaymentInfo> payments = new List<PaymentInfo>();

            foreach (var person in vm.PersonPayments)
            {
                decimal overpay = 0;

                if (person.Amount > requiredPerPerson)
                {
                    overpay = person.Amount - requiredPerPerson;
                }

                decimal finalTipForPerson = sharedTipPerPerson + overpay;

                PaymentInfo payment = new PaymentInfo
                {
                    TableID = vm.TableID,
                    TotalAmountToPay = person.Amount,
                    TipAmount = finalTipForPerson,
                    PaymentMethod = person.PaymentMethod,
                    Feedback = person.Feedback,
                    OrderID = vm.OrderID,
                    PaymentDatetime = DateTime.Now
                };

                payments.Add(payment);
            }

            return payments;
        }


        //helper methods "SplitUnEqually" to make the code cleaner and more readable
        private IActionResult ShowInitialUnEqualForm(int tableId, decimal totalAmount, decimal vatLow, decimal vatHigh)
        {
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

        private IActionResult SetupUnEqualPayment(int tableId, decimal totalAmount, int numberOfPeople, decimal? tipAmount)
        {
            var (vatLow, vatHigh) = _paymentService.GetVATFromTableID(tableId);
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
        private bool ValidateUnequalSplit(SplitPaymentViewModel vm)
        {
            decimal totalEntered = vm.PersonPayments.Sum(p => p.Amount);
            if (totalEntered != vm.TotalWithTip)
            {
                ModelState.AddModelError("", $"Total paid (€{totalEntered:F2}) must exactly match the total with tip (€{vm.TotalWithTip:F2}).");
                return false;
            }
            return true;
        }
        // This line uses a lambda expression to transform each 'person' in vm.PersonPayments
        // into a new PaymentInfo object, and collects them all into a list.
        // The .Select() applies this to every item, and .ToList() turns the result into a List<PaymentInfo>.
        private List<PaymentInfo> GenerateUnequalSplitPayments(SplitPaymentViewModel vm)
        {
            return vm.PersonPayments.Select(person => new PaymentInfo
            {
                TableID = vm.TableID,
                TotalAmountToPay = person.Amount,
                TipAmount = 0,
                PaymentDatetime = DateTime.Now,
                Feedback = person.Feedback,
                PaymentMethod = person.PaymentMethod,
                OrderID = vm.OrderID
                // VAT will be added later in PaymentService/PrepareSplitPayments
            }).ToList();
        }


        //helper methods "PayNext" to make the code cleaner and more readable
        private bool ValidateNextPersonPayment(SplitPersonPayment person, decimal remaining)
        {
            if (person.Amount <= 0)
            {
                ModelState.AddModelError("", "Amount must be greater than €0.");
                return false;
            }
            if (person.Amount > remaining)
            {
                ModelState.AddModelError("", $"This person is trying to overpay. Remaining: €{remaining:F2}");
                return false;
            }
            return true;
        }

        private PaymentInfo CreateNextPayment(SplitPersonPayment person, SplitPaymentViewModel vm, SplitPaymentViewModel setup)
        {
            return new PaymentInfo
            {
                TableID = vm.TableID,
                TotalAmountToPay = person.Amount,
                TipAmount = setup.TipAmount / setup.NumberOfPeople,
                PaymentMethod = person.PaymentMethod,
                Feedback = person.Feedback,
                VATLow = setup.VATLow * (person.Amount / setup.TotalAmount),
                VATHigh = setup.VATHigh * (person.Amount / setup.TotalAmount),
                OrderID = setup.OrderID,
                PaymentDatetime = DateTime.Now
            };
        }
        private decimal GetAlreadyPaid(List<PaymentInfo> payments)
        {
            decimal total = 0;
            foreach (var p in payments)
                total += p.TotalAmountToPay;
            return total;
        }

        private SplitPersonPayment? GetFirstPersonPayment(SplitPaymentViewModel vm)
        {
            foreach (var p in vm.PersonPayments)
                return p;
            return null;
        }

        private IActionResult ReturnValidationView(SplitPaymentViewModel vm, decimal alreadyPaid, decimal remaining)
        {
            ViewBag.Remaining = remaining;
            ViewBag.TotalPaid = alreadyPaid;
            return View("SplitUnEqually", vm);
        }

        private bool IsLastPersonAndIncorrectAmount(int current, int total, decimal amount, decimal remaining)
        {
            if (current == total && amount != remaining)
            {
                ModelState.AddModelError("", $"Last person must pay exactly the remaining amount (€{remaining:F2}). You entered €{amount:F2}.");
                return true;
            }
            return false;
        }

        private bool IsNotLastAndOverpaying(int current, int total, decimal amount, decimal remaining)
        {
            if (current < total && amount > remaining)
            {
                ModelState.AddModelError("", $"This person is trying to overpay. Remaining: €{remaining:F2}.");
                return true;
            }
            return false;
        }

        private IActionResult CompletePaymentAndReturn(int tableId, List<PaymentInfo> payments)
        {
            _paymentService.CreateAndFinishSplitPayment(payments);
            _paymentSetups.Remove(tableId);
            _ongoingPayments.Remove(tableId);
            return View("PaymentConfirmation", payments);
        }


    }
}
