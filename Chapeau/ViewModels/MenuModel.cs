
using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc;
using Chapeau.Enums;

namespace Chapeau.ViewModels
{
    public class MenuModel
    {

        public List<MenuFilterModel> MenuItems { get; set; }
        public int? SelectedCardID { get; set; }
        public Category? SelectedCategory { get; set; }


    }
}
