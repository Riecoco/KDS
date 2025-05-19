using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Threading.Tasks;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Services;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class OrderController : Controller
    {
        private readonly IPaymentService _paymentService;

        public OrderController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        // Dummy data for testing
        public IActionResult ViewTableOrder(int tableId)
        {
            var dummyOrder = new OrderSummary
            {
                TableID = tableId,
                Items = new List<OrderItemSummary>
            {
                new OrderItemSummary
                {
                    ItemName = "Pasta Carbonara",
                    Quantity = 2,
                    UnitPrice = 11.00m,
                    VATRate = 0.09m
                },
                new OrderItemSummary
                {
                    ItemName = "Grilled Salmon",
                    Quantity = 1,
                    UnitPrice = 18.00m,
                    VATRate = 0.21m
                },
                new OrderItemSummary
                {
                    ItemName = "Soft Drink",
                    Quantity = 2,
                    UnitPrice = 2.50m,
                    VATRate = 0.09m
                }
            }
            };

            return View(dummyOrder);
        }

        [HttpPost]
        public IActionResult FinishPayment(PaymentInfo payment)
        {
            Console.WriteLine("Payment Info:");
            Console.WriteLine($"TableID: {payment.TableID}");
            Console.WriteLine($"BillID: {payment.BillID}");
            Console.WriteLine($"TotalAmount: {payment.TotalAmount}");
            Console.WriteLine($"VATLow: {payment.VATLow}");
            Console.WriteLine($"VATHigh: {payment.VATHigh}");
            Console.WriteLine($"TipAmount: {payment.TipAmount}");
            Console.WriteLine($"PaymentDatetime: {payment.PaymentDatetime}");

            var order = new OrderSummary
            {
                TableID = payment.BillID, // consider verifying this logic
                Items = new List<OrderItemSummary>
                {
                    new OrderItemSummary { ItemName = "Pasta", Quantity = 2, UnitPrice = 10m, VATRate = 0.09m },
                    new OrderItemSummary { ItemName = "Salmon", Quantity = 1, UnitPrice = 20m, VATRate = 0.21m }
                }
            };

            payment.TableID = order.TableID;
            payment.VATLow = order.LowVAT;
            payment.VATHigh = order.HighVAT;
            payment.PaymentDatetime = DateTime.Now;

            bool success = _paymentService.FinishPayment(payment);
            Console.WriteLine($"Payment processed: {success}");

            TempData["Message"] = success
                ? "✅ Payment processed successfully."
                : "❌ Payment failed.";

            return RedirectToAction("ViewTableOrder", new { tableId = payment.TableID });
        }
    }
}
