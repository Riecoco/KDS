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
            return _ordersRepo.GetOrdersByStatusAndRole(OrderStatus.Uncompleted, role);
        }

        public List<Orders> GetCompleted(string role)
        {
            return _ordersRepo.GetOrdersByStatusAndRole(OrderStatus.Completed, role);
        }
        public OrderSummary GetOrderSummary(int tableId)
        {
            return _ordersRepo.GetOrderSummary(tableId);
        }

    }
}
