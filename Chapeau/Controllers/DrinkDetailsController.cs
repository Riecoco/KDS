using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class DrinkDetailsController : Controller
    {
        private readonly IDrinkDetails _drinkDetails;

        public DrinkDetailsController(IDrinkDetails drinkDetails)
        {
            _drinkDetails = drinkDetails;
        }

        public IActionResult Index()
        {
            List<DrinkDetailsModel> drinkDetails = _drinkDetails.GetAll();
            return View();
        }
    }
}
