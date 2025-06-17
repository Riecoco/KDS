using Chapeau.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Chapeau.Services
{
    public class HomeService : IHomeService
    {
        private readonly ILogger<HomeService> _logger;

        public HomeService(ILogger<HomeService> logger)
        {
            _logger = logger;
        }

        public User? GetLoggedInUser(HttpContext httpContext)
        {
            try
            {
                return httpContext.Session.GetObject<User>("LoggedInUser");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving logged in user from session");
                return null;
            }
        }

        public async Task SignOutUser(HttpContext httpContext)
        {
            try
            {
                await httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error signing out user");
                throw;
            }
        }
    }
}