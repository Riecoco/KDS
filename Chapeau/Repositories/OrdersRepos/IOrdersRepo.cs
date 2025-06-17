using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
using Microsoft.Data.SqlClient;
using Chapeau.Enums;

namespace Chapeau.Repositories.OrdersRepos;
public interface IOrdersRepo
{
    //Nana Yaa's methods
    List<Orders> GetAll();
    List<Orders> GetOrdersByStatusAndRole(bool IsCompleted, Role role);
    void ChangeOrderStatus(int orderID, bool isCompleted);

    //Micaela's methods
    Orders? GetByID(int tableId);
    void Add(Orders order);
    void Update(Orders order);
    void Delete(Orders order);

    Orders? GetActiveOrderByTable(int tableId);
    void StartNewOrder(Orders order);

    //Hanieh's methods
    OrderSummary GetOrderSummary(int tableId);
    //bool ReadyToserve(OrderedStatus orderedStatus);

    Orders? ReadOrder(SqlDataReader reader);
    // Fernando's method for drink and food statuses
    TableOrderStatus GetTableOrderStatus(int tableId);

}

