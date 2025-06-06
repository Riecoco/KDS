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

        public void InitializeMenuItem(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            _menuItemRepository.InitializeMenuItem(orderedItems);
        }
    }
}
