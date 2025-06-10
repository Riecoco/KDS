using Chapeau.Models.OrdersModels;
using Chapeau.Models;
namespace Chapeau.Repositories.OrdersRepos;

using Chapeau.ViewModels;

public interface IOrdersRepo
{
    //Nana Yaa's methods
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatusAndRole(bool IsCompleted, Role role);
    void ChangeOrderStatus(Orders order);

    //Micaela's methods
    Orders? GetByID(int tableId);
    void Add(Orders order);
    void Update(Orders order);
    void Delete(Orders order);

    //Hanieh's methods
    OrderSummary GetOrderSummary(int tableId);

}

