using Microsoft.AspNetCore.Mvc;
using Chapeau.Repositories;
using Chapeau.Models;
using Chapeau.ViewModels;
using System.Text.Json;
using Chapeau.Services.OrdersServices;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using System.Transactions;

namespace Chapeau.Controllers
{
    public class TakeOrderController : Controller
    {
        private readonly IMenuFilterRepository _menuFilter;
        private readonly ITableRepository _tableRepository;
        private readonly IOrdersRepo _ordersRepo;
        private readonly IOrderedItemRepo _orderedItemRepo;
        private readonly IMenuItemRepository _menu;

        public TakeOrderController(
            IMenuFilterRepository menuFilter,
            ITableRepository tableRepository,
            IOrdersRepo ordersRepo,
            IOrderedItemRepo orderedItemRepo,
            IMenuItemRepository menu)
        {
            _menuFilter = menuFilter;
            _tableRepository = tableRepository;
            _ordersRepo = ordersRepo;
            _orderedItemRepo = orderedItemRepo;
            _menu = menu;
        }

        public IActionResult IndexOrder(int? tableId, int? cardId, Category? category, string? orderItemsJson, bool isEdition = false)
        {
            var menuItems = _menuFilter.GetAll();
            var tables = _tableRepository.GetAllTables();

            if (cardId.HasValue)
                menuItems = menuItems.Where(m => m.CardID == cardId.Value).ToList();

            if (category.HasValue)
                menuItems = menuItems.Where(m => m.Category == category.Value).ToList();


            var viewModel = new TakeOrder
            {
                Tables = tables,
                MenuItems = menuItems.Select(m => new MenuItemModel(m.ItemID, m.Name, m.Stock, m.Price, m.Category, m.ServingType, m.CardID)).ToList(),
                IsEdition = isEdition,
                SelectedCardID = cardId,
                SelectedCategory = category,
                TableID = tableId ?? 0,
                OrderedItems = new List<OrderedItem>()
            };

            //If table is selected, and status is not free
            if (tableId.HasValue)
            {
                viewModel.OrderedItems = _orderedItemRepo.GetByTableId(tableId.Value);
            }

            if (!string.IsNullOrEmpty(orderItemsJson))
            {
                try
                {
                    var orderedItemDtos = JsonSerializer.Deserialize<List<OrderedItemDto>>(orderItemsJson);
                    if (orderedItemDtos != null)
                    {
                        viewModel.OrderedItems = orderedItemDtos.Select(dto => new OrderedItem
                        {
                            ItemID = dto.ItemId,
                            Name = dto.Name,
                            Price = dto.Price,
                            Quantity = dto.Quantity,
                            Note = dto.Note,
                            CreatedAt = DateTime.Now,
                            Status = PrepStatus.Ordered
                        }).ToList();
                    }
                }
                catch
                {
                    TempData["ErrorMessage"] = "Failed to restore order state.";
                }
            }
            return View("~/Views/Order/IndexOrder.cshtml", viewModel);

        }

        [HttpPost]
        public IActionResult Add(int tableId, string orderItemsJson)
        {
            if (tableId <= 0 || string.IsNullOrEmpty(orderItemsJson))
            {
                TempData["ErrorMessage"] = "Please select a table and add at least one item.";
                return RedirectToAction("IndexOrder");
            }

            List<OrderedItemDto>? items;
            try
            {
                items = JsonSerializer.Deserialize<List<OrderedItemDto>>(orderItemsJson);
            }
            catch
            {
                TempData["ErrorMessage"] = "Invalid order data.";
                return RedirectToAction("IndexOrder");
            }

            if (items == null || items.Count == 0)
            {
                TempData["ErrorMessage"] = "No items in the order.";
                return RedirectToAction("IndexOrder");
            }

            foreach (var item in items)
            {
                if (item.Quantity <= 0)
                {
                    TempData["ErrorMessage"] = $"Invalid quantity for item {item.Name}.";
                    return RedirectToAction("IndexOrder");
                }
            }

            var order = new Orders
            {
                TableID = tableId,
                OrderedAt = DateTime.Now,
                IsCompleted = false
            };

            _ordersRepo.StartNewOrder(order);

            foreach (var dto in items)
            {
                var orderItem = new OrderedItem
                {
                    OrderID = order.OrderID,
                    ItemID = dto.ItemId,
                    Quantity = dto.Quantity,
                    Note = dto.Note,
                    CreatedAt = DateTime.Now,
                    Status = PrepStatus.Ordered,
                    Name = dto.Name,
                    Price = dto.Price
                };

                _orderedItemRepo.Add(orderItem);
            }

            TempData["SuccessMessage"] = "Order saved successfully.";
            return RedirectToAction("IndexOrder", new { tableId });
        }

        public IActionResult StartNewOrder(int tableId)
        {
            try
            {
                var newOrder = new Orders(0, tableId, false, DateTime.Now, null);
                // _ordersRepo.StartNewOrder(newOrder);

                return RedirectToAction("IndexOrder", new { tableId });
            }
            catch (Exception ex)
            {
                ViewBag.Warnings = new List<string> { ex.Message };
                ViewData["Title"] = "Order Details";
                return RedirectToAction("IndexOrder", new { tableId });
            }
        }


        [HttpPost]
        public IActionResult UpdateOrder(int tableId, string orderItemsJson)
        {
            try
            {
                if (tableId <= 0)
                {
                    TempData["ErrorMessage"] = "Please select a table.";
                    return RedirectToAction("IndexOrder");
                }

                var newItems = JsonSerializer.Deserialize<List<OrderedItemDto>>(orderItemsJson);
                var currentTable = _tableRepository.GetTableById(tableId);
                if (newItems == null || !newItems.Any())
                {
                    TempData["ErrorMessage"] = "No items in the order.";
                    return RedirectToAction("IndexOrder");
                }

                using (var transaction = new TransactionScope())
                {
                    // Obtener o crear la orden
                    var existingOrder = _ordersRepo.GetActiveOrderByTable(tableId);
                    if (existingOrder == null)
                    {
                        existingOrder = new Orders
                        {
                            TableID = tableId,
                            OrderedAt = DateTime.Now,
                            IsCompleted = false
                        };
                        _ordersRepo.StartNewOrder(existingOrder);


                        if (existingOrder.OrderID == null || existingOrder.OrderID <= 0)
                        {
                            throw new Exception("Failed to create new order");
                        }
                    }

                    // Obtener items actuales
                    var currentItems = _orderedItemRepo.GetByOrderId(existingOrder.OrderID);

                    // Procesar actualización
                    foreach (var dto in newItems)
                    {
                        var existingItem = currentItems.FirstOrDefault(i => i.ItemID == dto.ItemId);

                        if (existingItem != null)
                        {
                            // Actualizar item existente
                            existingItem.Quantity = dto.Quantity;
                            existingItem.Note = dto.Note;
                            existingItem.Status = PrepStatus.Ordered;
                            existingItem.Name = dto.Name;
                            existingItem.Price = dto.Price;
                            _orderedItemRepo.Update(existingItem);
                        }
                        else
                        {
                            // Agregar nuevo item
                            var newItem = new OrderedItem
                            {
                                OrderID = existingOrder.OrderID,
                                ItemID = dto.ItemId,
                                Quantity = dto.Quantity,
                                Note = dto.Note,
                                CreatedAt = DateTime.Now,
                                Status = PrepStatus.Ordered,
                                Name = dto.Name,
                                Price = dto.Price
                            };
                            _orderedItemRepo.AddNewItem(newItem);
                        }
                    }

                    // Eliminar items que ya no están en la orden
                    foreach (var currentItem in currentItems)
                    {
                        if (!newItems.Any(ni => ni.ItemId == currentItem.ItemID))
                        {
                            _orderedItemRepo.Delete(currentItem);
                        }
                    }

                    //Updating Table status after order is saved
                    _tableRepository.SetTableStatus(tableId, Status.Occupied);

                    transaction.Complete();
                    TempData["SuccessMessage"] = "Order updated successfully!";
                    return RedirectToAction("IndexOrder", new { tableId });
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating order: {ex.Message}";
                return RedirectToAction("IndexOrder");

            }
        }




    }


}
