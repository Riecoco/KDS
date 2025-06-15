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
        private readonly IOrderedItemService _orderedItemService; // This service will be used to manage ordered items, including their preparation status
        private const string UnavailableSessionKey = "UnavailableTableIDs";

        public TableController(ITableServices tableServices, IOrdersService ordersService, IOrderedItemService orderedItemService)
        {
            _tableServices = tableServices;
            _ordersService = ordersService;
            _orderedItemService = orderedItemService; 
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
            foreach (var table in allTables)
            {
                UpdateTableStatusBasedOnOrders(table.TableID);
            }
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
       
        [HttpPost]
        public IActionResult SetStatus(int tableId, Status status)
        {
            // Only check if someone is trying to set to Free
            if (status == Status.Free)
            {
                // Check, is there a pending order?
                var order = _ordersService.GetByID(tableId);
                if (order != null && !order.IsCompleted)
                {
                    TempData["Error"] = "Cannot free table with pending order.";
                    return RedirectToAction("ManageTables");
                }

                // Then check running orders (prep status of drink and food)
                var orderStatus = _ordersService.GetTableOrderStatus(tableId);
                bool hasRunningOrders = (orderStatus.HasDrinks && orderStatus.DrinkStatus != PrepStatus.Ready_to_serve) ||
                                       (orderStatus.HasFood && orderStatus.FoodStatus != PrepStatus.Ready_to_serve);

                if (hasRunningOrders)
                {
                    TempData["Error"] = "Cannot free table while orders are still being prepared.";
                    return RedirectToAction("ManageTables");
                }
            }

            _tableServices.SetTableStatus(tableId, status);
            UpdateTableStatusBasedOnOrders(tableId);  // Recheck the status based on orders (this will override to Occupied if needed)

            return RedirectToAction("ManageTables");
        }

        [HttpPost]
        public IActionResult MarkReady(int tableId)
        {
            try
            {
                // Get the current order
                var order = _ordersService.GetByID(tableId);
                if (order != null)
                {
                    // Mark the order as completed
                    order.IsCompleted = true;
                    _ordersService.Update(order);
                }
                return RedirectToAction("ManageTables");
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Failed to mark order as served: " + ex.Message;
                return RedirectToAction("ManageTables");
            }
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
        private void UpdateTableStatusBasedOnOrders(int tableId)
        {
            // Check for any orders (pending or completed)
            var order = _ordersService.GetByID(tableId);
            var orderStatus = _ordersService.GetTableOrderStatus(tableId);

            bool shouldBeOccupied = false;

            // Case 1: Has any order that's not completed
            if (order != null && !order.IsCompleted)
            {
                shouldBeOccupied = true;
            }
            // Case 2: Has any drinks or food in any prep status
            if (orderStatus.HasDrinks || orderStatus.HasFood)
            {
                shouldBeOccupied = true;
            }
            // If any condition indicates the table should be occupied, set it
            if (shouldBeOccupied)
            {
                var currentTable = _tableServices.GetTableById(tableId);
                if (currentTable.Status != Status.Occupied)
                {
                    _tableServices.SetTableStatus(tableId, Status.Occupied);
                }
            }
        }
    }
}

