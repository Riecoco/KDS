using Chapeau.Models;
using Chapeau.Services;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Services.OrdersServices;

namespace Chapeau.Controllers
{
    public class OrderController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly IOrdersService _ordersService;

        public OrderController(IPaymentService paymentService, IOrdersService ordersService)
        {
            _ordersService = ordersService;
            _paymentService = paymentService;
        }
        [HttpGet]
        public IActionResult ViewTableOrder(int tableId)
        {
            var summary = _ordersService.GetOrderSummary(tableId);

            if (summary.Items == null || !summary.Items.Any())
                return View("ViewTableOrder", summary); // VATs will remain 0 here

            var (lowVAT, highVAT) = _paymentService.CalculateVAT(summary.Items);
            summary.LowVAT = lowVAT;
            summary.HighVAT = highVAT;

            return View("ViewTableOrder", summary);
        }

        [HttpPost]
        public IActionResult FinishPayment(PaymentInfo payment) // move it to the
        {
            try
            {
                var order = _ordersService.GetOrderSummary(payment.TableID);

                if (!_ordersService.IsValidOrder(order))
                    return RedirectToViewOrderWithError(payment.TableID, "❌ No active order found.");

                _paymentService.PrepareSinglePaymentInfo(payment, order);

                bool success = _paymentService.FinishPayment(payment);
                TempData["Message"] = success ? "✅ Payment completed and table marked as free." : "❌ Payment failed.";

                if (success)
                {
                    TempData["ShowPaymentModal"] = true;
                    return View("~/Views/Payment/PaymentConfirmation.cshtml", new List<PaymentInfo> { payment });
                }

                return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
            }
            catch (Exception ex)
            {
                Console.WriteLine("❌ Exception during payment processing: " + ex.Message);
                TempData["Message"] = "❌ Something went wrong while processing the payment.";
                return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
            }
        }

    

        // Redirects to the ViewTableOrder action with an error message.
        private IActionResult RedirectToViewOrderWithError(int tableId, string message)
        {
            TempData["Message"] = message;
            return RedirectToAction("ViewTableOrder", new { tableId });
        }
    }
}
