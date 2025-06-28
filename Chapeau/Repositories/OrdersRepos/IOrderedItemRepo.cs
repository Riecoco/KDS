using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories.OrdersRepos
{
    public interface IOrderedItemRepo
    {
        Models.OrdersModels.OrderedItem? GetById(int id);


        void Delete(OrderedItem item);
        void Update(OrderedItem item);
        void AddNewItem(OrderedItem item);
     
        List<OrderedItem> GetByOrderId(int orderId);
        List<OrderedItem> GetByTableId(int tableId);
    }
}
