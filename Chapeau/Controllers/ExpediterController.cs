using Chapeau.Repositories.OrdersRepos;
using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels.OrdersViewModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Services;

namespace Chapeau.Controllers
{
    [Route("Expediter")]
    public class ExpediterController : Controller
    {
        private readonly IOrdersService _ordersService;
        private readonly IOrderedItemService _orderedItemService;

        public ExpediterController(IOrdersService ordersService, IOrderedItemService orderedItemService)
        {
            _ordersService = ordersService;
            _orderedItemService = orderedItemService;
        }
        [HttpGet("")]
        public IActionResult Index()
        {
            // Return the user that is currently logged in
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
            ViewData["LoggedInUser"] = loggedInUser;

            // Check if loggedInUser is null to avoid null reference issues
            if (loggedInUser == null)
            {
                // Handle the case where no user is logged in (e.g., redirect to login page)
                return RedirectToAction("Login", "Users");
            }

            List<ViewModels.OrdersViewModels.OrderedItemsDisplayViewModel> items = _orderedItemService.GetItemsByRole(loggedInUser.Role);

            // Mock running orders for demonstration purposes
            //List<Orders> runningOrders = new List<Orders>()
            //{
            //    new Orders(1, 1, IsCompleted.Uncompleted, new DateTime(2025, 5, 15, 23, 4, 20), "I want curry"),
            //    new Orders(2, 3, IsCompleted.Uncompleted, new DateTime(2025, 5, 15, 23, 17, 20), "I want curry")
            //};

            List<Orders> runningOrders = _ordersService.GetRunning(loggedInUser.Role);

            OrdersNItemsViewModel ordersNItemsViewModel = new OrdersNItemsViewModel(runningOrders, items);
            return View(ordersNItemsViewModel);
        }
    }
}
