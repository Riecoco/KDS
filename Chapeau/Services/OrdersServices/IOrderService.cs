using Chapeau.Models.OrdersModels;
using Chapeau.Models;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderService
    {
        List<Order> GetCompleted(User user);
        List<Order> GetRunning(User user);
        void CompleteOrRecallAnOrder(Order order);
        Order? GetOrderWithDetails(int tableId);
        bool IsValidOrder(Order? summary);
    }
}
