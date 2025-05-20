using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Views.Model;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;


namespace Chapeau.Controllers
{
    public class MenuCardItemViewController : Controller
    {
        private readonly IMenuItemCardViewRepository _menuCardIetemRepository;


        public MenuCardItemViewController(IMenuItemCardViewRepository menuItemCardView)
        {
            _menuCardIetemRepository = menuItemCardView;
        }

        public IActionResult Index(int? cardId, Category? category)
        {
            List<MenuItemCardViewModel> items;

            if (cardId.HasValue && category.HasValue)
            {
                items = _menuCardIetemRepository.GetByCardAndCategory(cardId.Value, category.Value);
            }
                else if (cardId.HasValue)
            {
                items = _menuCardIetemRepository.GetByCardID(cardId.Value);
            }
            else if (category.HasValue)
            {
                items = _menuCardIetemRepository.GetByCategory(category.Value);
            }
            else
            {
                items = _menuCardIetemRepository.GetAll();
            }

            var model = new MenuModel
            {
                MenuItems = items,
                SelectedCardID = cardId,
                SelectedCategory = category
            };

            return View(model);
        }


    }
}
