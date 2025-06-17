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
        public IActionResult FinishPayment(PaymentInfo payment)
        {
            try
            {
                var order = _ordersService.GetOrderSummary(payment.TableID);

                if (!IsValidOrder(order))
                    return RedirectToViewOrderWithError(payment.TableID, "❌ No active order found.");

                PreparePaymentInfo(payment, order);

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

        //Helper method "finishPayment" to make the code cleaner and shorter method

        //checks if the order is valid and has items
        private bool IsValidOrder(OrderSummary? order)
        {
            return order != null && order.Items != null && order.Items.Any();
        }

        // Prepares the payment info by calculating total amount, VAT, and setting the order ID.
        private void PreparePaymentInfo(PaymentInfo payment, OrderSummary order)
        {
            decimal tip = payment.TipAmount ?? 0;
            payment.TotalAmountToPay = order.TotalAmount + tip;
            var (lowVAT, highVAT) = _paymentService.CalculateVAT(order.Items);
            payment.VATLow = lowVAT;
            payment.VATHigh = highVAT;
            payment.PaymentDatetime = DateTime.Now;
            payment.OrderID = order.OrderID;
        }

        // Redirects to the ViewTableOrder action with an error message.
        private IActionResult RedirectToViewOrderWithError(int tableId, string message)
        {
            TempData["Message"] = message;
            return RedirectToAction("ViewTableOrder", new { tableId });
        }
    }
}
