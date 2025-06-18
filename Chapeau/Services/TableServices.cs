using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Services.OrdersServices;
using Chapeau.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Chapeau.Services
{
    public class TableServices : ITableServices
    {
        private readonly ITableRepository _tableRepository;
        private readonly Lazy<IOrdersService> _lazyOrdersService;
        private readonly IOrderedItemService _orderedItemService;

        public TableServices(ITableRepository tableRepository, Lazy<IOrdersService> ordersService, IOrderedItemService orderedItemService)
        {
            _tableRepository = tableRepository;
            _lazyOrdersService = ordersService;
            _orderedItemService = orderedItemService;
        }

        public List<Tables> GetAllTables()
        {
            try
            {
                return _tableRepository.GetAllTables();
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public Tables GetTableById(int id)
        {
            try
            {
                return _tableRepository.GetTableById(id);
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public void SetTableStatus(int tableId, Status status)
        {
            try
            {
                _tableRepository.SetTableStatus(tableId, status);
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public void EnsureTableOccupied(int tableId)
        {
            try
            {
                var table = GetTableById(tableId);
                if (table.Status != Status.Occupied)
                {
                    SetTableStatus(tableId, Status.Occupied);
                }
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public bool UpdateTableStatusBasedOnOrders(int tableId)
        {
            try
            {
                // Check for any orders (pending or completed)
                var order = _lazyOrdersService.Value.GetByID(tableId);
                var orderStatus = _lazyOrdersService.Value.GetTableOrderStatus(tableId);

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
                    var currentTable = GetTableById(tableId);
                    if (currentTable.Status != Status.Occupied)
                    {
                        SetTableStatus(tableId, Status.Occupied);
                    }
                }

                return shouldBeOccupied;
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public bool CanTableBeFreed(int tableId)
        {
            try
            {
                // Check for pending orders
                var order = _lazyOrdersService.Value.GetByID(tableId);
                if (order != null && !order.IsCompleted)
                {
                    return false;
                }

                // Check running orders (prep status of drink and food)
                var orderStatus = _lazyOrdersService.Value.GetTableOrderStatus(tableId);
                bool hasRunningOrders = (orderStatus.HasDrinks && orderStatus.DrinkStatus != PrepStatus.Ready_to_serve) ||
                                       (orderStatus.HasFood && orderStatus.FoodStatus != PrepStatus.Ready_to_serve);

                return !hasRunningOrders;
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public void MarkOrderAsServed(int tableId)
        {
            try
            {
                var order = _lazyOrdersService.Value.GetByID(tableId);
                if (order != null)
                {
                    // Update order completion status
                    order.IsCompleted = true;
                    _lazyOrdersService.Value.Update(order);

                    // Mark all items as served
                    var orderStatus = _lazyOrdersService.Value.GetTableOrderStatus(tableId);
                    if (orderStatus.HasFood)
                    {
                        _orderedItemService.ChangeFoodCoursePrepStatus(order.OrderID, Category.Main, PrepStatus.Served);
                    }
                    if (orderStatus.HasDrinks)
                    {
                        _orderedItemService.ChangeFoodCoursePrepStatus(order.OrderID, Category.Soft, PrepStatus.Served);
                    }
                }
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public string DetermineTableOrderStatus(int tableId, TableOrderStatus orderStatus)
        {
            try
            {
                var order = _lazyOrdersService.Value.GetByID(tableId);

                // Determine status based on order and preparation status
                bool allItemsReady = (!orderStatus.HasFood || orderStatus.FoodStatus == PrepStatus.Ready_to_serve) &&
                                    (!orderStatus.HasDrinks || orderStatus.DrinkStatus == PrepStatus.Ready_to_serve);

                return order == null ? "No Order" :
                       order.IsCompleted ? "Completed" :
                       allItemsReady ? "Ready to Serve" : "Pending";
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        public ManageTablesViewModel PrepareManageTablesViewModel(List<int> unavailableIds)
        {
            try
            {
                var allTables = GetAllTables() ?? new List<Tables>();

                // Update all tables' statuses
                foreach (var table in allTables)
                {
                    UpdateTableStatusBasedOnOrders(table.TableID);
                }

                var viewModel = new ManageTablesViewModel
                {
                    AvailableTables = allTables.Where(t => !unavailableIds.Contains(t.TableID)).ToList(),
                    UnavailableTables = allTables.Where(t => unavailableIds.Contains(t.TableID)).ToList(),
                    Table = allTables.FirstOrDefault(),
                    TableOrderStatuses = new Dictionary<int, TableOrderStatus>()
                };

                // Process each available table
                foreach (var table in viewModel.AvailableTables)
                {
                    var orderStatus = _lazyOrdersService.Value.GetTableOrderStatus(table.TableID);
                    viewModel.TableOrderStatuses[table.TableID] = orderStatus;

                    // Set table status
                    table.CurrentOrderStatus = DetermineTableOrderStatus(table.TableID, orderStatus);
                }

                return viewModel;
            }
            catch (Exception ex)
            {
                // Consider logging the exception
                throw;
            }
        }

        // Additional helper method to improve the SetStatus method
        public bool CanChangeTableStatus(int tableId, Status status)
        {
            // If trying to free a table, check if it can be freed or nein
            if (status == Status.Free)
            {
                return CanTableBeFreed(tableId);
            }

            // For other status changes, green light
            return true;
        }
    }
}
