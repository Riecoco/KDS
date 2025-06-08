using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Services;
using Chapeau.Services.OrdersServices;
using Chapeau.Services.OrdersServices; // Add this
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Chapeau.ViewModels;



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

        //public IActionResult ManageTables()
        //{
        //    var allTables = _tableServices.GetAllTables() ?? new List<Tables>();
        //    var unavailableIds = GetUnavailableTableIdsFromSession();

        //    // Get all running orders (not completed)
        //    var runningOrders = _ordersService.GetAll().Where(o => !o.IsCompleted).ToList();

        //    // Set CurrentOrderStatus for each table
        //    foreach (var table in allTables)
        //    {
        //        var order = runningOrders.FirstOrDefault(o => o.TableID == table.TableID);
        //        table.CurrentOrderStatus = order != null ? "Running Order" : "No Active Order";
        //    }

        //    var viewModel = new ViewModels.ManageTablesViewModel
        //    {
        //        AvailableTables = allTables.Where(t => !unavailableIds.Contains(t.TableID)).ToList(),
        //        UnavailableTables = allTables.Where(t => unavailableIds.Contains(t.TableID)).ToList(),
        //        Table = allTables.FirstOrDefault()
        //    };

        //    return View(viewModel);
        //}

        public IActionResult ManageTables()
        {
            var allTables = _tableServices.GetAllTables() ?? new List<Tables>();
            var unavailableIds = GetUnavailableTableIdsFromSession();

            var viewModel = new ManageTablesViewModel
            {
                AvailableTables = allTables.Where(t => !unavailableIds.Contains(t.TableID)).ToList(),
                UnavailableTables = allTables.Where(t => unavailableIds.Contains(t.TableID)).ToList(),
                Table = allTables.FirstOrDefault()
            };

            foreach (var table in viewModel.AvailableTables)
            {
                // This assumes GetByID returns an OrderModel
                var order = _ordersService.GetByID(table.TableID);

                if (order != null)
                {
                    // Show status like "Ordered", "Preparing", "Ready"
                    table.CurrentOrderStatus = order.IsCompleted ? "Completed" : "Pending";
                }
                else
                {
                    table.CurrentOrderStatus = "No Order";
                }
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

