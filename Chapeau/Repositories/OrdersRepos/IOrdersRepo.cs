using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos;

using Chapeau.ViewModels;

public interface IOrdersRepo
{
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatusAndRole(bool IsCompleted, string role);
    OrderSummary GetOrderSummary(int tableId);

}

