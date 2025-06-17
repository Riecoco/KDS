using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        List<Models.OrdersModels.OrderedItem> GetItemsByRole(Role role);
        Models.OrdersModels.OrderedItem? GetById(int id);
        void ChangePrepStatus(Models.OrdersModels.OrderedItem item);
        void ChangeAllPrepStatus(PrepStatus status, int orderID);
        void ChangeFoodCoursePrepStatus(int orderID, Category category, PrepStatus status);


        void Delete(OrderedItem item);
        void Add(OrderedItem item);
        void Update(OrderedItem item);
        void UpdatedQuantity(OrderedItem item);
        decimal GetPrice(int orderId);
        void AddNewItem(OrderedItem item);
        void RemoveAllItemsFromOrder(int orderId);
        List<OrderedItem> GetByOrderId(int orderId);
        List<OrderedItem> GetByTableId(int tableId);
        void Note(int orderedItemId, string note);
    }
}
