using Chapeau.Models.OrdersModels;
using Chapeau.Enums;

namespace Chapeau.Services.OrdersServices
{
    public interface IOrderManagerService
    {
        List<Orders> GrabRunningOrders(Role role);
        List<Orders> GrabCompletedOrders(Role role);
    }
}
