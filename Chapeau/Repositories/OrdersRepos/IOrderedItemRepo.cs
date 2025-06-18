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
        void Update(OrderedItem item);
        void AddNewItem(OrderedItem item);
     
        List<OrderedItem> GetByOrderId(int orderId);
        List<OrderedItem> GetByTableId(int tableId);
    }
}
