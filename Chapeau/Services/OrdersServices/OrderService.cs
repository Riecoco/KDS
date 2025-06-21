using Chapeau.Models;
using Chapeau.Models.OrdersModels;
using Chapeau.Repositories.OrdersRepos;

namespace Chapeau.Services.OrdersServices
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;

        public OrderService(IOrderRepository orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public List<Order> GetRunning(User user)
        {
            return GetOrdersByStatus(user, false);
        }

        public List<Order> GetCompleted(User user)
        {
            return GetOrdersByStatus(user, true);
        }

        List<Order> GetOrdersByStatus(User user, bool isCompleted)
        {
            return _orderRepo.GetOrdersByRole(user)
                .Where(order => order.IsCompleted == isCompleted)
                .ToList(); //linq queries are ienummerable so I have to change to list
        }

    }
}
