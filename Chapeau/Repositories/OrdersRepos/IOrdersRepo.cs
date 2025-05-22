using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos;
using Chapeau.ViewModels;

    public interface IOrdersRepo

{
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatus(OrderStatus orderStatus);
    OrderSummary GetOrderSummary(int tableId);

}

