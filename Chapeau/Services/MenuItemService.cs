using Chapeau.Models;
using Chapeau.Repositories;

namespace Chapeau.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public MenuItemService(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }

        public List<MenuItemModel> GetAll()
        {
            return _menuItemRepository.GetAll();
        }

        public Dictionary<int, List<MenuItemModel>> GroupMenuItemsById(List<MenuItemModel> menuItems)
        {
            return _menuItemRepository.GroupMenuItemsById(menuItems);
        }
        public void AddMenuItemstoOrderedItemsByItemId(List<Models.OrdersModels.OrderedItem> orderedItems, Dictionary<int, List<MenuItemModel>> menuItems)
        {
            _menuItemRepository.AddMenuItemstoOrderedItemsByItemId(orderedItems, menuItems);
        }
    }
}
