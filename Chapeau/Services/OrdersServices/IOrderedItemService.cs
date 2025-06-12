using Chapeau.Models;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Services.OrdersServices
{
    public interface IOrderedItemService
    {
        Models.OrdersModels.OrderedItem? GetById(int id);
        List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role);
        Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems);
        void ChangePrepStatus(Models.OrdersModels.OrderedItem item);
        void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status);
        void MarkCategoryPreparing(int orderID, Category category);
        void MarkCategoryReady(int orderID, Category category);
    }
}
