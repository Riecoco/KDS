using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();
<<<<<<< Updated upstream
        List<Orders> GetRunning(string role);
        List<Orders> GetCompleted(string role);
=======
        List<Orders> GetRunning();
        List<Orders> GetCompleted();
        OrderSummary GetOrderSummary(int tableId);

>>>>>>> Stashed changes
    }
}
