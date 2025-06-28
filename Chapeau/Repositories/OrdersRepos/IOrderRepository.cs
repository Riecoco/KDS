using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderRepository
    {
        Order? GetOrderByOrderId(int id, List<Order> orders);
        List<Order> GetOrdersByRole(User user);
        void CompleteOrRecallAnOrder(Order order);
        Order? GetOrderWithDetails(int tableId);
    }
}
