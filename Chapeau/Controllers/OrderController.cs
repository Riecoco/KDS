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
        private readonly IOrderService _orderService;

        public OrderController(IPaymentService paymentService, IOrderService orderService)
        {
            _orderService = orderService;
            _paymentService = paymentService;
        }
        [HttpGet]
        public IActionResult ViewTableOrder(int tableId)
        {
            var summary = _orderService.GetOrderWithDetails(tableId);

            if (summary.Items == null || !summary.Items.Any())
                return View("ViewTableOrder", summary); // VATs will remain 0 here

            var (lowVAT, highVAT) = _paymentService.CalculateVAT(summary.Items);
            summary.LowVAT = lowVAT;
            summary.HighVAT = highVAT;

            return View("ViewTableOrder", summary);
        }
    }
}
