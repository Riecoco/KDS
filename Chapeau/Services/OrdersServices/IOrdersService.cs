using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();

        List<Orders> GetRunning();
        List<Orders> GetCompleted();
        OrderSummary GetOrderSummary(int tableId);
    }
}
