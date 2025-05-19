using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;
namespace Chapeau.Controllers
{
    public class Menu_Card_ItemController : Controller
    {

        private readonly IMenuCardItem _menuCardItem;

        public Menu_Card_ItemController(IMenuCardItem menuCardItem)
        {
            _menuCardItem = menuCardItem;
        }
        public IActionResult Index()
        {
            List<Menu_Card_Item> menuIetm = _menuCardItem.GetAll();
            return View(menuIetm);
        }
    }


}
