using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class MenuItemController : Controller
    {
        private readonly IMenuItemRepository _menuItemRepository;

        public MenuItemController(IMenuItemRepository menuItemRepository)
        {
            _menuItemRepository = menuItemRepository;
        }


        public IActionResult Index()
        {
            List<MenuItemModel> menuIetm = _menuItemRepository.GetAll();
            return View(menuIetm);
           
        }
        
    }
}
