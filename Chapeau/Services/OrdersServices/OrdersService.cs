using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories;
using Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

namespace Chapeau.Services.OrdersServices
{
    public class OrdersService : IOrdersService
    {
        private readonly IOrdersRepo _ordersRepo;
        public OrdersService(IOrdersRepo ordersRepo)
        {
            _ordersRepo = ordersRepo;
        }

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

        public void ChangeOrderStatus(Orders order)
        {
            _ordersRepo.ChangeOrderStatus(order);
        }

        //Micaela's methods
        public Orders? GetByID(int tableId)
        {
            return _ordersRepo.GetByID(tableId);
        }

        public void Add(Orders order)
        {
            _ordersRepo.Add(order);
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
        public OrderSummary GetOrderSummary(int tableId)
        {
            return _ordersRepo.GetOrderSummary(tableId);
        }
        // Fernando's method for drink and food status test
        public TableOrderStatus GetTableOrderStatus(int tableId)
        {
            return _ordersRepo.GetTableOrderStatus(tableId);
        }
    }
}
