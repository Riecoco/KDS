using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<OrderedItem> GetItemsByRole(string role);
        Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem> orderedItems);
        OrderedItem? GetById(int id);
        void ChangePrepStatus(OrderedItem item);
    }
}
