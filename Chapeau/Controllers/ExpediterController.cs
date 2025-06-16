using Chapeau.Models.OrdersModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;

namespace Chapeau.Controllers
{
    [Route("Expediter")]
    public class ExpediterController : Controller
    {
        private readonly IOrdersService _ordersService;
        private readonly IOrderedItemService _orderedItemService;
        private readonly IOrderManagerService _orderManagerService;

        public ExpediterController(IOrdersService ordersService, IOrderedItemService orderedItemService, IOrderManagerService orderManagerService)
        {
            _ordersService = ordersService;
            _orderedItemService = orderedItemService;
            _orderManagerService = orderManagerService;
        }

        [HttpGet("")]
        public IActionResult Index()
        {
            // Return the user that is currently logged in
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
            ViewData["LoggedInUser"] = loggedInUser;

            ViewData["IsCompletedView"] = false;

            // Check if loggedInUser is null to avoid null reference issues
            if (loggedInUser == null)
            {
                // Handle the case where no user is logged in (e.g., redirect to login page)
                return RedirectToAction("Login", "Users");
            }

            List<Orders> runningOrders = _orderManagerService.GrabRunningOrders(loggedInUser.Role);

            return View(runningOrders);

        }

        [HttpGet("GetCompleted")]
        public IActionResult GetCompleted()
        {
            // Return the user that is currently logged in
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
            ViewData["LoggedInUser"] = loggedInUser;

            ViewData["IsCompletedView"] = true;

            // Check if loggedInUser is null to avoid null reference issues
            if (loggedInUser == null)
            {
                // Handle the case where no user is logged in (e.g., redirect to login page)
                return RedirectToAction("Login", "Users");
            }
            List<Orders> completedOrders = _orderManagerService.GrabCompletedOrders(loggedInUser.Role);
            return View("Index", completedOrders);
        }

        [HttpPost("ChangePrepStatus")]
        public IActionResult ChangePrepStatus(int orderedItemID, int status)
        {
            try
            {
                var item = _orderedItemService.GetById(orderedItemID);
                if (item != null)
                {
                    item.Status = (Models.OrdersModels.PrepStatus)status;
                    _orderedItemService.ChangePrepStatus(item);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeAllToPreparing")]
        public IActionResult ChangeAllToPreparing(int orderID)
        {
            try
            {
                _orderedItemService.ChangeAllToPreparing(orderID);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeAllToReady")]
        public IActionResult ChangeAllToReady(int orderID)
        {
            try
            {
                _orderedItemService.ChangeAllToReady(orderID);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("ChangeOrderStatus")]
        public IActionResult ChangeOrderStatus(int orderID, bool isCompleted)
        {
            try
            {
                _ordersService.ChangeOrderStatus(orderID, isCompleted);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("MarkInPrep")]
        public IActionResult MarkInPrep(int orderID, Category category)
        {
            try
            {
                _orderedItemService.MarkCategoryPreparing(orderID, category);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost("MarkReady")]
        public IActionResult MarkReady(int orderID, Category category)
        {
            try
            {
                _orderedItemService.MarkCategoryReady(orderID, category);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            return RedirectToAction("Index");
        }
    }
}

