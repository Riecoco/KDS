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
   

        // // Dummy data for testing
        // public IActionResult ViewTableOrder(int tableId)
        // {
        //     var dummyOrder = new OrderSummary
        //     {
        //         TableID = tableId,
        //         Items = new List<OrderItemSummary>
        //     {
        //         new OrderItemSummary
        //         {
        //             ItemName = "Pasta Carbonara",
        //             Quantity = 2,
        //             UnitPrice = 11.00m,
        //             VATRate = 0.09m
        //         },
        //         new OrderItemSummary
        //         {
        //             ItemName = "Grilled Salmon",
        //             Quantity = 1,
        //             UnitPrice = 18.00m,
        //             VATRate = 0.21m
        //         },
        //         new OrderItemSummary
        //         {
        //             ItemName = "Soft Drink",
        //             Quantity = 2,
        //             UnitPrice = 2.50m,
        //             VATRate = 0.09m
        //         }
        //     }
        //     };

        //     return View(dummyOrder);
        // }
        public IActionResult ViewTableOrder(int tableId)
        {
            var summary = _ordersService.GetOrderSummary(tableId);

            Console.WriteLine($"DEBUG: Got summary for table {tableId}, item count = {summary.Items?.Count}");

            if (summary.Items == null || !summary.Items.Any())
                return NotFound("No orders found for this table.");

            return View(summary);
        }


       
        [HttpPost]
        public IActionResult FinishPayment(PaymentInfo payment)
        {
            var order = _ordersService.GetOrderSummary(payment.TableID);

            if (order == null || order.Items == null || !order.Items.Any())
            {
                TempData["Message"] = "❌ No active order found.";
                return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
            }

            // Use order data to calculate actual VATs
            payment.VATLow = order.LowVAT;
            payment.VATHigh = order.HighVAT;
            payment.PaymentDatetime = DateTime.Now;
            payment.OrderID = order.OrderID;

            // Store payment and update related order
            bool success = _paymentService.FinishPayment(payment);


            TempData["OrderFinished"] = success;
            TempData["Message"] = success
                ? "✅ Payment completed and table marked as free."
                : "❌ Payment failed.";

            return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        }

        // public IActionResult FinishPayment(PaymentInfo payment)
        // {
        //     Console.WriteLine("Payment Info:");
        //     Console.WriteLine($"TableID: {payment.TableID}");
        //     Console.WriteLine($"BillID: {payment.BillID}");
        //     Console.WriteLine($"TotalAmount: {payment.TotalAmount}");
        //     Console.WriteLine($"VATLow: {payment.VATLow}");
        // Console.WriteLine($"VATHigh: {payment.VATHigh}");
        // Console.WriteLine($"TipAmount: {payment.TipAmount}");
        // Console.WriteLine($"PaymentDatetime: {payment.PaymentDatetime}");

        // // Simulated order (this might eventually come from a real source)
        // var order = new OrderSummary
        // {
        //     TableID = payment.BillID, // Simulate mapping BillID as TableID (you might want to clarify this logic)
        //     Items = new List<OrderItemSummary>
        //     {
        //         new OrderItemSummary { ItemName = "Pasta", Quantity = 2, UnitPrice = 10m, VATRate = 0.09m },
        //         new OrderItemSummary { ItemName = "Salmon", Quantity = 1, UnitPrice = 20m, VATRate = 0.21m }
        //     }
        // };

        // // Update payment info
        // payment.TableID = order.TableID;
        // payment.VATLow = order.LowVAT;
        // payment.VATHigh = order.HighVAT;
        //     payment.PaymentDatetime = DateTime.Now;


        //     bool success = _paymentService.FinishPayment(payment);
        //     Console.WriteLine($"Payment processed: {success}");

        //     // Log the result of the repository method
        //     Console.WriteLine($"FinishPayment result: {success}");

        //     TempData["Message"] = success
        //         ? "✅ Payment processed successfully."
        //         : "❌ Payment failed.";

        //     return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        // }
    }
}
