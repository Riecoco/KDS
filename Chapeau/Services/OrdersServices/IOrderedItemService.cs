using Chapeau.Models.OrdersModels;
using Chapeau.ViewModels.OrdersViewModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        List<OrderedItem> GetItemsByRole(string role);
        Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem> orderedItems);
        void AddOrderedItemstoOrdersByOrderId(List<Orders> orders, Dictionary<int, List<OrderedItem>> orderedItems);
        void ChangePrepStatus(OrderedItem item);
        OrderedItem? GetById(int id);
    }
}
