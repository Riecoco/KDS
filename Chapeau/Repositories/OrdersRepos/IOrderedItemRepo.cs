using Chapeau.Models;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role);
        Dictionary<int, List<Models.OrdersModels.OrderedItem>> GroupOrderedItemsByOrderId(List<Models.OrdersModels.OrderedItem> orderedItems);
        Models.OrdersModels.OrderedItem? GetById(int id);
        void ChangePrepStatus(Models.OrdersModels.OrderedItem item);
    }
}
