using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();
        List<Orders> GetRunning(string role);
        List<Orders> GetCompleted(string role);
        OrderSummary GetOrderSummary(int tableId);
    }
}
