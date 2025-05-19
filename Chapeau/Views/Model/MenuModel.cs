
using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Views.Model
{
    public class MenuModel
    {

        public List<MenuItemCardViewModel> MenuItems { get; set; }
        public int? SelectedCardID { get; set; }
        public Category? SelectedCategory { get; set; }


    }
}
