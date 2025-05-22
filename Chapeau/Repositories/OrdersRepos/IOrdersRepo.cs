using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

    public interface IOrdersRepo
<<<<<<< Updated upstream
    {
        List<Orders> GetAll();
        List<Orders> GetOrdersByStatusAndRole(OrderStatus orderStatus, string role);
    }
=======
{
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatus(OrderStatus orderStatus);
    OrderSummary GetOrderSummary(int tableId);

>>>>>>> Stashed changes
}

