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

        public IActionResult ViewTableOrder(int tableId)
        {
            var summary = _ordersService.GetOrderSummary(tableId);

            Console.WriteLine($"DEBUG: Got summary for table {tableId}, item count = {summary.Items?.Count}");

            if (summary.Items == null || !summary.Items.Any())
                return View("ViewTableOrder", summary);
            // return NotFound("No orders found for this table.");

            return View(summary);
        }
        [HttpPost]
        public IActionResult FinishPayment(PaymentInfo payment)
        {
            Console.WriteLine($"✔ VAT Check → LowVAT: {payment.VATLow}, HighVAT: {payment.VATHigh}, Total: {payment.TotalAmountToPay}");

            var order = _ordersService.GetOrderSummary(payment.TableID);

            decimal tip = payment.TipAmount ?? 0;
            payment.TotalAmountToPay = order.TotalAmount + tip;

            payment.PaymentDatetime = DateTime.Now;

            // ✅ Assign full VAT
            payment.VATLow = order.LowVAT;
            payment.VATHigh = order.HighVAT;
            payment.OrderID = order.OrderID;

            bool success = _paymentService.CreateAndFinishPayment(payment);

            TempData["Message"] = success
                ? "✅ Payment completed and table marked as free."
                : "❌ Payment failed.";

            if (success)
            {
                TempData["ShowPaymentModal"] = true;

                var list = new List<PaymentInfo> { payment };
                return View("~/Views/Payment/PaymentConfirmation.cshtml", list);
            }

            return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        }




        // [HttpPost]
        // public IActionResult FinishPayment(PaymentInfo payment)
        // {
        //     var order = _ordersService.GetOrderSummary(payment.TableID);

        //     if (order == null || order.Items == null || !order.Items.Any())
        //     {
        //         // return Json(new { success = false, message = "❌ No active order found." });

        //         TempData["Message"] = "❌ No active order found.";
        //         return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        //     }

        //     // Use order data to calculate actual VATs
        //     payment.VATLow = order.LowVAT;
        //     payment.VATHigh = order.HighVAT;
        //     payment.PaymentDatetime = DateTime.Now;
        //     payment.OrderID = order.OrderID;

        //     // Store payment and update related order
        //     bool success = _paymentService.FinishPayment(payment);


        //     TempData["Message"] = success
        //     ? "✅ Payment completed and table marked as free."
        //     : "❌ Payment failed.";
        //     if (success)
        //     {
        //         TempData["ShowPaymentModal"] = true;
        //     }


        //     return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        // }

    }
}
