using Chapeau.Models.OrdersModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Enums;
using Chapeau.ViewModels;

namespace Chapeau.Controllers
{
    [Route("Expediter")]
    public class ExpediterController : Controller
    {
        private readonly IOrderService _orderService;

        public ExpediterController(IOrderService orderService)
        {
            _orderService = orderService;

        }

        [HttpGet("")]
        public IActionResult Index()
        {
            try
            {
                User? loggedInUser = SetLoggedInUser();
                if (loggedInUser != null)
                {
                    var orders = _orderService.GetRunning(loggedInUser);
                    OrderViewModel orderViewModel = new OrderViewModel(orders);
                    return View(orderViewModel);
                }
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = "Could not load orders: {ex.Message}";
            }
            return RedirectToAction("Login", "Users");
        }

        [HttpGet("GetCompleted")]
        public IActionResult GetCompleted()
        {
            
            User? loggedInUser = SetLoggedInUser();
            if (loggedInUser != null)
            {
                var orders = _orderService.GetCompleted(loggedInUser);
                OrderViewModel orderViewModel = new OrderViewModel(orders);
                return View(orderViewModel);
            }
            return RedirectToAction("Login", "Users");
        }

        User? SetLoggedInUser()
        {
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
            if (loggedInUser == null)
            {
                TempData["ErrorMessage"] = "Please login.";
                return null;
            }
            ViewData["LoggedInUser"] = loggedInUser;
            return loggedInUser;
        }
    }
}

