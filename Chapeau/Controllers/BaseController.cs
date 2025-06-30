using Chapeau.Models;
using Microsoft.AspNetCore.Mvc;

namespace Chapeau.Controllers
{
    public class BaseController : Controller
    {
        protected User? LoggedInUser
        {
            get
            {
                return HttpContext.Session.GetObject<User>("LoggedInUser");
            }
        }
    }
}
