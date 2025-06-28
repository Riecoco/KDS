using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderRepository
    {
        Order? GetOrderById(int id, List<Order> orders);
        List<Order> GetOrdersByRole(User user);
        Order? GetOrderWithDetails(int tableId);
    }
}
