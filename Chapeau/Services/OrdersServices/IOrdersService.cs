using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();
        List<Orders> GetRunning(Role role);
        List<Orders> GetCompleted(Role role);
        void ChangeOrderStatus(int orderID, bool isCompleted);

        //Micaela's methods
        Orders? GetByID(int tableId);
        void Add(Orders order);
        void Update(Orders order);
        void Delete(Orders order);

        //Hanieh's methods
        OrderSummary GetOrderSummary(int tableId);
        bool IsValidOrder(OrderSummary? order);
        // Fernando's method for drink and food status test
        TableOrderStatus GetTableOrderStatus(int tableId);
    }
}
