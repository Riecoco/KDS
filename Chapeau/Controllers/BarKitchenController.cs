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
        private readonly IOrderItemService _orderItemService;

        public BarKitchenController(IOrderService orderService, IOrderItemService orderItemService)
        {
            _orderService = orderService;
            _orderItemService = orderItemService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            return GetHandler(loggedInUser =>
            {
                List<Order> runningOrders = _orderService.GetRunningOrders(loggedInUser);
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
                List<Order> completedOrders = _orderService.GetCompletedOrders(loggedInUser);
                ViewData["IsCompletedView"] = true;
                BarKitchenViewModel bKVM = new BarKitchenViewModel(completedOrders);
                return View("Index", bKVM);
            });
        }

        [HttpPost("ChangeItemStatus")]
        public IActionResult ChangeItemStatus(OrderItem item)
        {
            try
            {
                _orderItemService.ChangeItemStatus(item);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeCourseStatus")]
        public IActionResult ChangeCourseStatus(OrderItem item)
        {
            try
            {
                _orderItemService.ChangeCourseStatus(item);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeOrderStatus")]
        public IActionResult ChangeOrderStatus(OrderItem item)
        {
            try
            {
                _orderItemService.ChangeOrderStatus(item);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
            }
            return RedirectToAction("Index");
        }

        [HttpPost("CompleteOrRecallAnOrder")]
        public IActionResult CompleteOrRecallAnOrder(Order order)
        {
            try
            {
                _orderService.CompleteOrRecallAnOrder(order);
            }
            catch(Exception ex)
            {
                TempData["ErrorMessage"] = $"{ex.Message}";
            }
            return RedirectToAction("Index");
        }

        private IActionResult GetHandler(Func<User, IActionResult> action)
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

