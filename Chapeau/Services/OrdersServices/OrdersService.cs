using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

namespace Chapeau.Services.OrdersServices
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepo _ordersRepo;
        private readonly ITableServices _tableServices;

        public OrdersService(IOrdersRepo ordersRepo, ITableServices tableServices) // Inject ITableServices
        {
            _ordersRepo = ordersRepo;
            _tableServices = tableServices;
        }

        //Nana Yaa's code
        public List<Orders> GetAll()
        {
            return _ordersRepo.GetAll();
        }

        public List<Orders> GetRunning(Role role)
        {
            return _ordersRepo.GetOrdersByStatusAndRole(false, role);
        }

        public List<Orders> GetCompleted(Role role)
        {
            return _ordersRepo.GetOrdersByStatusAndRole(true, role);
        }

        public void ChangeOrderStatus(int orderID, bool isCompleted)
        {
            _ordersRepo.ChangeOrderStatus(orderID, isCompleted);
        }

        //Micaela's methods
        public Orders? GetByID(int tableId)
        {
            return _ordersRepo.GetByID(tableId);
        }

        public void Add(Orders order)
        {
            _ordersRepo.Add(order);
            _tableServices.EnsureTableOccupied(order.TableID); //Added by Fernando to ensure table is marked as occupied when an order is added
        }
        public void Update(Orders order)
        {
            _ordersRepo.Update(order);
        }
        public void Delete(Orders order)
        {
            _ordersRepo.Delete(order);
        }

        //Hanieh's methods
        // Checks if the order summary is valid (not null and has items).
        public OrderSummary GetOrderSummary(int tableId)
        {
            return _ordersRepo.GetOrderSummary(tableId);
        }
        
         //checks if the order is valid and has items
        public bool IsValidOrder(OrderSummary? summary)
        {
            return summary != null && summary.Items != null && summary.Items.Any();
        }
        
        // Fernando's method for drink and food status test
        public TableOrderStatus GetTableOrderStatus(int tableId)
        {
            return _ordersRepo.GetTableOrderStatus(tableId);
        }
    }
}
