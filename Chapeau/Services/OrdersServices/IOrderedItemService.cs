using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        List<OrderedItem> GetItemsByRole(string role);
        Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem> orderedItems);
        void ChangePrepStatus(OrderedItem item);
        OrderedItem? GetById(int id);
    }
}
