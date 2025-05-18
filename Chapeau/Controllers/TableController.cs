using Microsoft.AspNetCore.Mvc;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Services;
using System.Collections.Generic;

namespace Chapeau.Controllers
{
    public class TableController : Controller
    {
        private readonly ITableServices _tableServices;

        public TableController(ITableServices tableServices)
        {
            _tableServices = tableServices;
        }

        // GET: Table
        public IActionResult Index()
        {
            List<Tables> tables = _tableServices.GetAllTables();
            return View(tables);
        }

        // GET: Table/Details/5
        public IActionResult Details(int id)
        {
            var table = _tableServices.GetTableById(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(table);
        }

        // GET: Table/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Table/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Tables table)
        {
            if (ModelState.IsValid)
            {
                _tableServices.CreateTable(table);
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }

        // GET: Table/Edit/5
        public IActionResult Edit(int id)
        {
            var table = _tableServices.GetTableById(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(table);
        }

        // POST: Table/Edit/
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Tables table)
        {
            if (id != table.TableID)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                _tableServices.UpdateTable(table);
                return RedirectToAction(nameof(Index));
            }
            return View(table);
        }

        // GET: Table/Delete/5
        public IActionResult Delete(int id)
        {
            var table = _tableServices.GetTableById(id);
            if (table == null)
            {
                return NotFound();
            }
            return View(table);
        }

        // POST: Table/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            _tableServices.DeleteTable(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
