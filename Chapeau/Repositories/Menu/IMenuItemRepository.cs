using Microsoft.Data.SqlClient;
using Chapeau.Models;
using Chapeau.Enums;
using Chapeau.Models.OrdersModels;
namespace Chapeau.Repositories
{
    public interface IMenuItemRepository
    {
        List<MenuItemModel> GetAll();
        MenuItemModel? GetById(int ItemId);

        List<MenuItemModel> GetByCategory(Category category);
        void ReduceStockAfterOrder(Orders orders);

        MenuItemModel? ReadMenuItem(SqlDataReader reader);

        //Nana Yaa's code
        void InitializeMenuItem(List<Models.OrdersModels.OrderedItem> orderedItems);

    }
}
