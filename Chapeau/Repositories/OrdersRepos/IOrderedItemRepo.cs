using Chapeau.Models;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role);
        Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems);
        Models.OrdersModels.OrderedItem? GetById(int id);
        void ChangePrepStatus(Models.OrdersModels.OrderedItem item);
        void ChangeAllPrepStatus(PrepStatus status, int orderID);
        void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status);
    }
}
