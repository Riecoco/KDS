using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos;

using Chapeau.ViewModels;

public interface IOrdersRepo
{
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatusAndRole(OrderStatus orderStatus, string role);
    OrderSummary GetOrderSummary(int tableId);

}

