using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Chapeau.Repositories;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class OrderController : Controller
    {
        private readonly DbOrdersRepository _orderRepo;

        public OrderController(DbOrdersRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }
          public IActionResult ViewTableOrder(int tableId)
        {
            OrderSummary summary = _orderRepo.GetOrderSummary(tableId);

            if (summary.Items == null || !summary.Items.Any())
                return NotFound("No orders found for this table.");

            return View(summary);
        }
    }


}