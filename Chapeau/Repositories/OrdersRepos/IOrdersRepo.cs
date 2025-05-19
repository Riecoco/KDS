using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrdersRepo
    {
        List<Orders> GetAll();
        List<Orders> GetOrdersByStatus(OrderStatus orderStatus);
    }
}
