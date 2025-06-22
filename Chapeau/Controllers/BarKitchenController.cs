using Chapeau.Models.OrdersModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Enums;
using Chapeau.ViewModels;

namespace Chapeau.Controllers
{
    [Route("BarKitchen")]
    public class BarKitchenController : Controller
    {
        private readonly IOrderService _orderService;

        public BarKitchenController(IOrderService orderService)
        {
            _orderService = orderService;

        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return GetHandler(loggedInUser =>
            {
                List<Order> runningOrders = _orderService.GetRunning(loggedInUser);
                ViewData["IsCompletedView"] = false;
                BarKitchenViewModel bKVM = new BarKitchenViewModel(runningOrders);
                return View(bKVM);
            });
        }

        [HttpGet("GetCompleted")]
        public IActionResult GetCompleted()
        {
            return GetHandler(loggedInUser =>
            {
                List<Order> completedOrders = _orderService.GetCompleted(loggedInUser);
                ViewData["IsCompletedView"] = true;
                BarKitchenViewModel bKVM = new BarKitchenViewModel(completedOrders);
                return View("Index",bKVM);
            });
        }

        public IActionResult GetHandler(Func<User, IActionResult> action)
        {
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
            if (loggedInUser == null)
            {
                TempData["ErrorMessage"] = "Please login.";
                return RedirectToAction("Login", "Users");
            }
            ViewData["LoggedInUser"] = loggedInUser;
            return action(loggedInUser);
        }
    }
}

