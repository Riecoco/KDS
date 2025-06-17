using Chapeau.Enums;
using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;


namespace Chapeau.Controllers
{
    public class MenuController : Controller
    {
        private readonly IMenuFilterRepository _menuCardIetemRepository;


        public MenuController(IMenuFilterRepository menuItemCardView)
        {
            _menuCardIetemRepository = menuItemCardView;
        }

        public IActionResult Index(int? cardId, Category? category)
        {
            List<MenuFilterModel> items;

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
