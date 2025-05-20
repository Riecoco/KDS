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
        private readonly IUsersService _usersService;

        public ExpediterController(IOrdersService ordersService, IOrderedItemService orderedItemService, IUsersService usersService)
        {
            _ordersService = ordersService;
            _orderedItemService = orderedItemService;
            _usersService = usersService;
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

            string? role = _usersService.GetRoleById(loggedInUser.StaffID);

            // Check if role is null to avoid passing a null argument
            if (string.IsNullOrEmpty(role))
            {
                // Handle the case where the role is not found (e.g., show an error message)
                //return View("Error", new ErrorViewModel { Message = "User role not found." });
                throw new Exception("User role not found");
            }

            List<ViewModels.OrdersViewModels.OrderedItemsDisplayViewModel> items = _orderedItemService.GetItemsByRole(role);

            // Mock running orders for demonstration purposes
            //List<Orders> runningOrders = new List<Orders>()
            //{
            //    new Orders(1, 1, OrderStatus.Uncompleted, new DateTime(2025, 5, 15, 23, 4, 20), "I want curry"),
            //    new Orders(2, 3, OrderStatus.Uncompleted, new DateTime(2025, 5, 15, 23, 17, 20), "I want curry")
            //};

            List<Orders> runningOrders = _ordersService.GetRunning(role);

            OrdersNItemsViewModel ordersNItemsViewModel = new OrdersNItemsViewModel(runningOrders, items);
            return View(ordersNItemsViewModel);
        }
    }
}
