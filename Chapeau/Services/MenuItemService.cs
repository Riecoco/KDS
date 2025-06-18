using Chapeau.Models;
using Chapeau.Repositories;

namespace Chapeau.Services
{
    public class MenuItemService : IMenuItemService
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public MenuItemService(IMenuItemRepository menuItemRepository)
        {
            try
            {
                _menuItemRepository = menuItemRepository;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public List<MenuItemModel> GetAll()
        {
            return _menuItemRepository.GetAll();
        }

        public void InitializeMenuItem(List<Models.OrdersModels.OrderedItem> orderedItems)
        {
            try
            {
                _menuItemRepository.InitializeMenuItem(orderedItems);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
