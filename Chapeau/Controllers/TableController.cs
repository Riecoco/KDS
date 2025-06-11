using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.Services;
using Chapeau.Services.OrdersServices;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;



namespace Chapeau.Controllers
{
    public class TableController : Controller
    {
        private readonly ITableServices _tableServices;
        private readonly IOrdersService _ordersService; 
        private readonly IOrderedItemService _orderedItemService; // Add this
        private const string UnavailableSessionKey = "UnavailableTableIDs";

        public TableController(ITableServices tableServices, IOrdersService ordersService, IOrderedItemService orderedItemService)
        {
            _tableServices = tableServices;
            _ordersService = ordersService;
            _orderedItemService = orderedItemService; // Assign
        }

        public IActionResult Index()
        {
            List<Tables> tables = _tableServices.GetAllTables();
            return View(tables);
        }
        public IActionResult ManageTables()
        {
            var allTables = _tableServices.GetAllTables() ?? new List<Tables>();
            var unavailableIds = GetUnavailableTableIdsFromSession();

            var viewModel = new ManageTablesViewModel
            {
                AvailableTables = allTables.Where(t => !unavailableIds.Contains(t.TableID)).ToList(),
                UnavailableTables = allTables.Where(t => unavailableIds.Contains(t.TableID)).ToList(),
                Table = allTables.FirstOrDefault(),
                TableOrderStatuses = new Dictionary<int, TableOrderStatus>() //Line added for drink and food statuses

            };

            foreach (var table in viewModel.AvailableTables)
            {
                //This two lines added testing drink and food statuses:
                var orderStatus = _ordersService.GetTableOrderStatus(table.TableID); 
                viewModel.TableOrderStatuses[table.TableID] = orderStatus;

                // This assumes GetByID returns an OrderModel
                var order = _ordersService.GetByID(table.TableID);
                //The following line are part of drink and food statuses
                table.CurrentOrderStatus = order != null
                    ? (order.IsCompleted ? "Completed" : "Pending")
                    : "No Order";
            }

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveTable(int TableID)
        {
            // Move from Unavailable to Available (remove from session)
            var unavailableIds = GetUnavailableTableIdsFromSession();
            unavailableIds.Remove(TableID);
            SaveUnavailableTableIdsToSession(unavailableIds);
            return RedirectToAction(nameof(ManageTables));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTable(int TableID)
        {
            // Move from Available to Unavailable (add to session)
            var unavailableIds = GetUnavailableTableIdsFromSession();
            if (!unavailableIds.Contains(TableID))
                unavailableIds.Add(TableID);
            SaveUnavailableTableIdsToSession(unavailableIds);
            return RedirectToAction(nameof(ManageTables));
        }
        //Testing to block status of tables with orders
        [HttpPost]
        public IActionResult SetStatus(int tableId, Status status)
        {
            // Only check for running orders if trying to set status to Free
            if (status == Status.Free)
            {
                var orderStatus = _ordersService.GetTableOrderStatus(tableId);

                // Check if there are any orders in Ordered or Preparing state
                bool hasRunningOrders = (orderStatus.HasDrinks && orderStatus.DrinkStatus != PrepStatus.Ready_to_serve) ||
                                       (orderStatus.HasFood && orderStatus.FoodStatus != PrepStatus.Ready_to_serve);

                if (hasRunningOrders)
                {
                    TempData["Error"] = "Cannot free table while orders are still being prepared.";
                    return RedirectToAction("ManageTables");
                }
            }

            _tableServices.SetTableStatus(tableId, status);
            return RedirectToAction("ManageTables");
        }



        private List<int> GetUnavailableTableIdsFromSession()
        {
            var json = HttpContext.Session.GetString(UnavailableSessionKey);
            return string.IsNullOrEmpty(json) ? new List<int>() : JsonSerializer.Deserialize<List<int>>(json);
        }

        private void SaveUnavailableTableIdsToSession(List<int> ids)
        {
            HttpContext.Session.SetString(UnavailableSessionKey, JsonSerializer.Serialize(ids));
        }
    }
}

