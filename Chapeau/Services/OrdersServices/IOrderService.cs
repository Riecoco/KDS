using Chapeau.Models.OrdersModels;
using Chapeau.Models;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderService
    {
        List<Order> GetCompletedOrders(User user);
        List<Order> GetRunningOrders(User user);
        void CompleteOrRecallAnOrder(Order order);
        Order? GetOrderWithDetails(int tableId);
        bool IsValidOrder(Order? summary);
    }
}
