using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrdersService
    {
        List<Orders> GetAll();
        List<Orders> GetRunning(string role);
        List<Orders> GetCompleted(string role);
        void ChangeOrderStatus(Orders order);

        //Micaela's methods
        Orders? GetByID(int tableId);
        void Add(Orders order);
        void Update(Orders order);
        void Delete(Orders order);

        //Hanieh's methods
        OrderSummary GetOrderSummary(int tableId);
        // Fernando's method for drink and food status test
        TableOrderStatus GetTableOrderStatus(int tableId);
    }
}
