using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class AlcoholTaxController : Controller
    {
        private readonly IAlcoholTax _alcoholTax;

        public AlcoholTaxController(IAlcoholTax alcoholTax)
        {
            _alcoholTax = alcoholTax;
        }

        public IActionResult Index()
        {
            List<AlcoholTaxModel> alcoholTaxes = _alcoholTax.GetAll();
            return View(alcoholTaxes);
        }
    }
}
