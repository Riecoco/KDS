using Chapeau.Models.OrdersModels;

namespace Chapeau.Services.OrdersServices
{
    public interface IOrderManagerService
    {
        List<Orders> GrabRunningOrders(string role);
        List<Orders> GrabCompletedOrders(string role);
    }
}
