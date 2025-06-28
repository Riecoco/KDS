using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
using Microsoft.Data.SqlClient;
using Chapeau.Enums;

namespace Chapeau.Repositories.OrdersRepos;
public interface IOrdersRepo
{
    Orders? GetByID(int tableId);
    void StartNewOrder(Orders order);

    //Hanieh's methods
    // OrderSummary GetOrderSummary(int tableId);
    //bool ReadyToserve(OrderedStatus orderedStatus);

    Orders? ReadOrder(SqlDataReader reader);
    // Fernando's method for drink and food statuses
    TableOrderStatus GetTableOrderStatus(int tableId);

}

