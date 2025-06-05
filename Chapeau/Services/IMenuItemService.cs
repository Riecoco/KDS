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
        Dictionary<int, List<MenuItemModel>> GroupMenuItemsById(List<MenuItemModel> menuItems);
        void AddMenuItemstoOrderedItemsByItemId(List<Models.OrdersModels.OrderedItem> orderedItems, Dictionary<int, List<MenuItemModel>> menuItems);
    }
}
