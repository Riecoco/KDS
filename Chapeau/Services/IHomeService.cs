using Chapeau.Models;

namespace Chapeau.Services
{
    public interface IHomeService
    {
        User? GetLoggedInUser(HttpContext httpContext);
        Task SignOutUser(HttpContext httpContext);
    }
}