using Chapeau.Models.OrdersModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Enums;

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
            //pass the loggedInUser as a parameter into the lambda expression/anonymous function
            return GetHandler((loggedInUser) =>
            {
                ViewData["IsCompletedView"] = false;

                List<Orders> runningOrders = _orderManagerService.GrabRunningOrders(loggedInUser!.Role);
                return View(runningOrders);
            }, "Login", "Users");
        }

        [HttpGet("GetCompleted")]
        public IActionResult GetCompleted()
        {
            return GetHandler((loggedInUser) =>
            {
                ViewData["IsCompletedView"] = true;

                List<Orders> completedOrders = _orderManagerService.GrabCompletedOrders(loggedInUser!.Role);
                return View("Index", completedOrders);
            }, "Index","");
        }

        [HttpPost("ChangePrepStatus")]
        public IActionResult ChangePrepStatus(int orderedItemID, int status)
        {
            return PostHandler(() =>
            {
                var item = _orderedItemService.GetById(orderedItemID);
                if (item != null)
                {
                    item.Status = (PrepStatus)status;
                    _orderedItemService.ChangePrepStatus(item);
                }
                return RedirectToAction("Index");
            });
        }

        [HttpPost("ChangeAllToPreparing")]
        public IActionResult ChangeAllToPreparing(int orderID)
        {
            return PostHandler(() =>
            {
                _orderedItemService.ChangeAllToPreparing(orderID);
                return RedirectToAction("Index");
            });
        }

        [HttpPost("ChangeAllToReady")]
        public IActionResult ChangeAllToReady(int orderID)
        {
            return PostHandler(() =>
            {
                _orderedItemService.ChangeAllToReady(orderID);
                return RedirectToAction("Index");
            });
        }

        [HttpPost("ChangeOrderStatus")]
        public IActionResult ChangeOrderStatus(int orderID, bool isCompleted)
        {
            return PostHandler(() =>
            {
                _ordersService.ChangeOrderStatus(orderID, isCompleted);
                return RedirectToAction("Index");
            });
        }

        [HttpPost("MarkInPrep")]
        public IActionResult MarkInPrep(int orderID, Category category)
        {
            return PostHandler(() =>
            {
                _orderedItemService.MarkCategoryPreparing(orderID, category);
                return RedirectToAction("Index");
            });
        }

        [HttpPost("MarkReady")]
        public IActionResult MarkReady(int orderID, Category category)
        {
            return PostHandler(() =>
            {
                _orderedItemService.MarkCategoryReady(orderID, category);
                return RedirectToAction("Index");
            });
        }

        // These two methods (GetHandler and PostHandler) help handle errors for GET and POST requests.
        // GetHandler retrieves the logged-in user from the session and puts it in ViewData, while both methods take a function (the main logic) as a parameter.
        // This avoids code repetition and keeps error handling consistent in all actions.
        IActionResult GetHandler(Func<User?, IActionResult> action, string page, string page2)
        {
            try
            {
                User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
                if (loggedInUser == null)
                {
                    TempData["ErrorMessage"] = "Please login.";
                    return RedirectToAction("Login", "Users");
                }
                ViewData["LoggedInUser"] = loggedInUser;
                return action(loggedInUser);//pass the loggedInUser to the action parameter
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                TempData["ErrorMessage"] = "An error occurred while retrieving orders or connecting to the database. You might have to login again.";
                return RedirectToAction(page, page2);
            }
        }

        IActionResult PostHandler(Func<IActionResult> action)
        {
            try
            {
                return action();
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                TempData["ErrorMessage"] = "There was an error while changing the status of the selected item(s).";
                return RedirectToAction("Index");
            }
        }
    }
}

