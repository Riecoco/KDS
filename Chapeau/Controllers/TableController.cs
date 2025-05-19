using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class TableController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
