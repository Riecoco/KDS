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

        public List<Orders> GetRunning(string role)
        {
            return _ordersRepo.GetOrdersByStatusAndRole(false, role); // Fixed: Replaced (bool)0 with false
        }

        public List<Orders> GetCompleted(string role)
        {
            return _ordersRepo.GetOrdersByStatusAndRole(true, role); // Fixed: Replaced 1 with true
        }

        public void ChangeOrderStatus(Orders order) //only change the status when all the items in the order are set to ready to serve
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
    }
}
