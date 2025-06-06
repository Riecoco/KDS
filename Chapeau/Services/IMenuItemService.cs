using Chapeau.Models;

namespace Chapeau.Services
{
    public interface IMenuItemService
    {
        List<MenuItemModel> GetAll();
        //MenuItemModel? GetById(int ItemId);

        //List<MenuItemModel> GetByCategory(Category category);
        //void Add(MenuItemModel menuItem);
        //void Update(MenuItemModel menuItem);
        //void Delecte(MenuItemModel menuItem);

        //Nana Yaa's code
        void InitializeMenuItem(List<Models.OrdersModels.OrderedItem> orderedItems);
    }
}
