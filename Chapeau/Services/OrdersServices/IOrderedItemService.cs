using Chapeau.Models;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role);
        Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems);
        void ChangePrepStatus(Models.OrdersModels.OrderedItem item);
        Models.OrdersModels.OrderedItem? GetById(int id);
    }
}
