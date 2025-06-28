using Chapeau.Models.OrdersModels;
using Chapeau.Models;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderService
    {
        List<Order> GetCompleted(User user);
        List<Order> GetRunning(User user);
        Order? GetOrderWithDetails(int tableId);
        bool IsValidOrder(Order? summary);
    }
}
