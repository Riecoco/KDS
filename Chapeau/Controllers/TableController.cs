using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Services;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;



namespace Chapeau.Controllers
{
    public class TableController : Controller
    {
        private readonly ITableServices _tableServices;
        private const string UnavailableSessionKey = "UnavailableTableIDs";

        public TableController(ITableServices tableServices)
        {
            _tableServices = tableServices;
        }

        public IActionResult Index()
        {
            List<Tables> tables = _tableServices.GetAllTables();
            return View(tables);
        }

        public IActionResult ManageTables()
        {
            var allTables = _tableServices.GetAllTables() ?? new List<Tables>();

            // Get unavailable table IDs from session
            var unavailableIds = GetUnavailableTableIdsFromSession();

            var viewModel = new ManageTablesViewModel
            {
                AvailableTables = allTables.Where(t => !unavailableIds.Contains(t.TableID)).ToList(),
                UnavailableTables = allTables.Where(t => unavailableIds.Contains(t.TableID)).ToList(),
                Table = allTables.FirstOrDefault()
            };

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

