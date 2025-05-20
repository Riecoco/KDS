using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;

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

    }
}
