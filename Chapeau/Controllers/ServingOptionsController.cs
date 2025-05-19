using Chapeau.Models;
using Chapeau.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class ServingOptionsController : Controller
    {
        private readonly IServingOptions _servigOptions;

        public ServingOptionsController(IServingOptions servigOptions)
        {
            _servigOptions = servigOptions;
        }

        public IActionResult Index()
        {
            List<ServingOptionsModel> servingOptions = _servigOptions.GetAll();
            return View(servingOptions);
        }
    }
}
