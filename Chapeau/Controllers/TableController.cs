using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Services;
using Chapeau.Services.OrdersServices;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.Json;

namespace Chapeau.Controllers
{
    public class TableController : Controller
    {
        private readonly ITableServices _tableServices;
        private readonly IOrdersService _ordersService;
        private const string UnavailableSessionKey = "UnavailableTableIDs";

        public TableController(ITableServices tableServices, IOrdersService ordersService, IOrderedItemService orderedItemService)
        {
            _tableServices = tableServices;
            _ordersService = ordersService;
        }

        public IActionResult Index()
        {
            try
            {
                List<Tables> tables = _tableServices.GetAllTables();
                return View(tables);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to load tables: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        public IActionResult ManageTables()
        {
            try
            {
                var unavailableIds = GetUnavailableTableIdsFromSession();
                var viewModel = _tableServices.PrepareManageTablesViewModel(unavailableIds);
                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to manage tables: {ex.Message}";
                return RedirectToAction("Error");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveTable(int TableID)
        {
            try
            {
                var unavailableIds = GetUnavailableTableIdsFromSession();
                unavailableIds.Remove(TableID);
                SaveUnavailableTableIdsToSession(unavailableIds);
                return RedirectToAction(nameof(ManageTables));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to remove table: {ex.Message}";
                return RedirectToAction("ManageTables");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTable(int TableID)
        {
            try
            {
                var unavailableIds = GetUnavailableTableIdsFromSession();
                if (!unavailableIds.Contains(TableID))
                    unavailableIds.Add(TableID);
                SaveUnavailableTableIdsToSession(unavailableIds);
                return RedirectToAction(nameof(ManageTables));
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to add table: {ex.Message}";
                return RedirectToAction("ManageTables");
            }
        }

        [HttpPost]
        public IActionResult SetStatus(int tableId, Status status)
        {
            try
            {
                if (!_tableServices.CanChangeTableStatus(tableId, status))
                {
                    TempData["Error"] = "Cannot change table status due to pending or running orders.";
                    return RedirectToAction("ManageTables");
                }

                _tableServices.SetTableStatus(tableId, status);
                return RedirectToAction("ManageTables");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to set table status: {ex.Message}";
                return RedirectToAction("ManageTables");
            }
        }

        [HttpPost]
        public IActionResult MarkReady(int tableId)
        {
            try
            {
                _tableServices.MarkOrderAsServed(tableId);
                TempData["Success"] = $"Table {tableId} order has been marked as served.";
                return RedirectToAction("ManageTables");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to mark order as served: {ex.Message}";
                return RedirectToAction("ManageTables");
            }
        }

        private List<int> GetUnavailableTableIdsFromSession()
        {
            try
            {
                var json = HttpContext.Session.GetString(UnavailableSessionKey);
                return string.IsNullOrEmpty(json) ? new List<int>() : JsonSerializer.Deserialize<List<int>>(json);
            }
            catch (Exception)
            {
                return new List<int>();
            }
        }

        private void SaveUnavailableTableIdsToSession(List<int> ids)
        {
            HttpContext.Session.SetString(UnavailableSessionKey, JsonSerializer.Serialize(ids));
        }
    }
}