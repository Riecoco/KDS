using Chapeau.Models;
using Chapeau.Repositories;
using Chapeau.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Net;
using System.Security.Claims;
using System.Text.Json;


namespace Chapeau.Controllers
{
    public class UsersController : Controller
    {
        private readonly IUsersService _usersService; 

        public UsersController(IUsersService usersService)
        {
            _usersService = usersService;
        }
        public IActionResult Index()
        {
            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
           
            ViewData["LoggedInUser"] = loggedInUser;

            List<User> users = _usersService.GetAll(); 
            // Return a default view or redirect if no user is logged in
            return View(users);
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginModel loginModel)
        {
            if (!ModelState.IsValid)
            {
                return View(loginModel);
            }
            User? user = _usersService.GetByLoginCredentials(loginModel.StaffID, loginModel.Password);
            if (user == null)
            {
                ViewBag.ErrorMessage = "Invalid username or password. Check your password.";
                return View(loginModel);
            }
            else
            {
                // Remember user in session
                HttpContext.Session.SetObject("LoggedInUser", user);

                // Create authentication claims
                var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, $"{user.Firstname} {user.Lastname}")
            // Add more claims as needed
        };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true
                };
//                •	Claim: A claim is a statement about a user(such as their name, role, or email) that can be used for authentication and authorization.
//•	ClaimTypes.Name: This is a standard claim type representing the user's name.
//•	$"{user.Firstname} {user.Lastname}": This combines the user's first and last name into a single string to use as the value for the Name claim.
//•	List<Claim>: The claims are stored in a list, which can be expanded to include more information(like roles or IDs) if needed.
//Purpose in the code:
//•	These claims are used to create a ClaimsIdentity, which is then used to sign in the user with cookie authentication.
//•	This allows the application to identify the user and potentially authorize access to certain parts of the site based on their claims.

                // Sign in the user
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    authProperties);

                return RedirectToAction("Index", "Home");
            }
        }
        [HttpGet]
        public IActionResult HashAllPasswords()
        {
            _usersService.UpdatePasswords();
            return Content("All passwords have been hashed.");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            // Clear session data if used
            HttpContext.Session.Clear();

            // Sign out the user
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            // Redirect to home or login 
            return RedirectToAction("Login", "Users");
        }
    }
}