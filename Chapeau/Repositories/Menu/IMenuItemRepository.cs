using Microsoft.Data.SqlClient;
using Chapeau.Models;
using Chapeau.Enums;
namespace Chapeau.Repositories
{
    public interface IMenuItemRepository
    {
        List<MenuItemModel> GetAll();
        MenuItemModel? GetById(int ItemId);

        List<MenuItemModel> GetByCategory(Category category);


        MenuItemModel? ReadMenuItem(SqlDataReader reader);

        //Nana Yaa's code
        void InitializeMenuItem(List<Models.OrdersModels.OrderedItem> orderedItems);

    }
}
