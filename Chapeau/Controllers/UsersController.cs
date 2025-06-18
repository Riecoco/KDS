//using Chapeau.Enums;
//using Chapeau.Models;
//using Chapeau.Repositories;
//using Chapeau.Services;
//using Microsoft.AspNetCore.Authentication;
//using Microsoft.AspNetCore.Authentication.Cookies;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Buffers.Text;
//using System.Collections.Generic;
//using System.Data;
//using System.IO;
//using System.Net;
//using System.Text.Json;


//namespace Chapeau.Controllers
//{
//    public class UsersController : Controller
//    {
//        private readonly IUsersService _usersService; 

//        public UsersController(IUsersService usersService)
//        {
//            _usersService = usersService;
//        }
//        public IActionResult Index()
//        {
//            User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");

//            ViewData["LoggedInUser"] = loggedInUser;

//            List<User> users = _usersService.GetAll(); 
//            // Return a default view or redirect if no user is logged in
//            return View(users);
//        }
//        [HttpGet]
//        public IActionResult Login()
//        {
//            return View();
//        }
//        [HttpPost]
//        public IActionResult Login(LoginModel loginModel)
//        {
//            if (!ModelState.IsValid)
//            {
//                return View(loginModel);
//            }

//            User? user = _usersService.GetByLoginCredentials(loginModel.StaffID, loginModel.Password);
//            if (user == null)
//            {
//                ViewBag.ErrorMessage = "Invalid username or password. Check your password.";
//                return View(loginModel);
//            }

//            // Store user in session
//            HttpContext.Session.SetObject("LoggedInUser", user);

//            // Role-based redirect
//            return user.Role switch
//            {
//                Role.Waiter => RedirectToAction("ManageTables", "Table"),
//                Role.Chef => RedirectToAction("Index", "Expediter"),
//                Role.Bartender => RedirectToAction("Index", "Expediter"),
//                Role.Manager => RedirectToAction("Index", "Home"),
//                _ => RedirectToAction("Login", "Users")
//            };
//        }
//        [HttpGet]
//        public IActionResult HashAllPasswords()
//        {
//            _usersService.UpdatePasswords();
//            return Content("All passwords have been hashed.");
//        }
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Logout()
//        {
//            {
//                // Clear the session and redirect
//                HttpContext.Session.Clear();
//                return RedirectToAction("Login", "Users");
//            }
//        }
//    }
//}

using Chapeau.Models;
using Chapeau.Services;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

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
            try
            {
                User? loggedInUser = HttpContext.Session.GetObject<User>("LoggedInUser");
                ViewData["LoggedInUser"] = loggedInUser;

                var users = _usersService.GetAll();
                return View(users);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error retrieving users: {ex.Message}";
                return RedirectToAction("Error", "Home");
            }
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginModel loginModel)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(loginModel);
                }
                var loginResult = _usersService.AuthenticateUser(loginModel.StaffID, loginModel.Password);

                if (!loginResult.IsSuccessful)
                {
                    ViewBag.ErrorMessage = loginResult.ErrorMessage;
                    return View(loginModel);
                }
                HttpContext.Session.SetObject("LoggedInUser", loginResult.User);
                return RedirectToAction(loginResult.RedirectAction, loginResult.RedirectController);
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = $"Login error: {ex.Message}";
                return View(loginModel);
            }
        }

        [HttpGet]
        public IActionResult HashAllPasswords()
        {
            try
            {
                _usersService.UpdatePasswords();
                return Content("All passwords have been hashed successfully.");
            }
            catch (Exception ex)
            {
                return Content($"Error hashing passwords: {ex.Message}");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Users");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error during logout: {ex.Message}";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}