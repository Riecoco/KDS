using Chapeau.Models;
using Chapeau.Models.OrdersModels;

namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderRepository
    {
        List<Order> GetOrdersByCard(int[] cardIds);
        void CompleteOrRecallAnOrder(Order order);
        Order? GetOrderWithDetails(int tableId);
    }
}
