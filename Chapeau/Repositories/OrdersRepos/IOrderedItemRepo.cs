using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<OrderedItem> GetItemsByRole(string role);
        Dictionary<int, List<OrderedItem>> GroupOrderedItemsByOrderId(List<OrderedItem> orderedItems);
        void AddOrderedItemstoOrdersByOrderId(List<Orders> orders, Dictionary<int, List<OrderedItem>> orderedItems);
        OrderedItem? GetById(int id);
        void ChangePrepStatus(OrderedItem item);
    }
}
