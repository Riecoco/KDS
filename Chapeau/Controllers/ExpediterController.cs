using Chapeau.Repositories.OrdersRepos;
using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels.OrdersViewModels;
using Chapeau.Services.OrdersServices;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class ExpediterController : Controller
    {
        private readonly IOrdersService _ordersService;
        public ExpediterController(IOrdersService ordersService)
        {
            _ordersService = ordersService;
        }
        public IActionResult Index()
        {
            //List<Orders> runningOrders = _ordersService.GetRunning();

            List<Orders> runningOrders = new List<Orders>()
            {
                new Orders(1,1,OrderStatus.Uncompleted,new DateTime(2025,5,15,23,4,20),"I want curry"),
                new Orders(2,3,OrderStatus.Uncompleted,new DateTime(2025,5,15,23,17,20),"I want curry")
            };
            OrdersNItemsViewModel ordersNItemsViewModel = new OrdersNItemsViewModel(runningOrders);
            return View(ordersNItemsViewModel);
        }

        
    }
}
