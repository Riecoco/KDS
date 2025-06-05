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
        private readonly IMenuItemService _menuItemService;

        public ExpediterController(IOrdersService ordersService, IOrderedItemService orderedItemService, IMenuItemService menuItemService)
        {
            _ordersService = ordersService;
            _orderedItemService = orderedItemService;
            _menuItemService = menuItemService;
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
            List<Orders> runningOrders = _ordersService.GetRunning(loggedInUser.Role);
            List<Models.OrdersModels.OrderedItem> orderedItems = _orderedItemService.GetItemsByRole(loggedInUser.Role);
            List<MenuItemModel> menuItems = _menuItemService.GetAll();

            _menuItemService.AddMenuItemstoOrderedItemsByItemId(orderedItems, _menuItemService.GroupMenuItemsById(menuItems));
            _orderedItemService.AddOrderedItemstoOrdersByOrderId(runningOrders, _orderedItemService.GroupOrderedItemsByOrderId(orderedItems));
            return View(runningOrders);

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

            [HttpPost("ChangeOrderStatus")]
            public IActionResult ChangeOrderStatus(Orders order)
            {
                try
                {
                    _ordersService.ChangeOrderStatus(order);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex);
                }
                return RedirectToAction("Index");
            }
        }
    }

