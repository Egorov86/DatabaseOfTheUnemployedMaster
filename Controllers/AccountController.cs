using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using WebApplication10.Data.Entities;
using WebApplication10.Models;
using WebApplication10.Services.Implementations;
using Microsoft.AspNetCore.Session;

namespace WebApplication10.Controllers
{
    public class AccountController : Controller
    {

        private readonly IUserRepositoryService _userService;

        public AccountController(IUserRepositoryService userService)
        {
            _userService = userService;
        }

        [AllowAnonymous]
        //[HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        private bool VerifyPassword(string plainTextPassword, byte[] hashedPassword)
        {
            return Enumerable.SequenceEqual(Encoding.UTF8.GetBytes(plainTextPassword), hashedPassword);
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userService.Authenticate(model.Username, model.Password);
                if (user != null)
                {
                    //HttpContext.Session.SetString("CurrentUser", user.Username);
                    //var currentUserFromSession = HttpContext.Session.GetString("CurrentUser");
                    //Debug.WriteLine($"CurrentUser from session: {currentUserFromSession}");
                    return RedirectToAction("Index", "Employee");
                }
                //if (user != null)
                //{
                //    //var currentUser = HttpContext.Session.GetString("CurrentUser");
                //    //Debug.WriteLine(currentUser); // Выведет значение ключа CurrentUser
                //    //HttpContext.Session.SetString("CurrentUser", user.Username);
                //    //HttpContext.Session.SetString("CurrentUser", user.Username);
                //    return RedirectToAction("Index", "Employee");
                //}
                else
                {                    
                    ModelState.AddModelError("", "Неверное имя пользователя или пароль.");
                    return View(model);
                }
            }

            return View(model);
        }

        [AllowAnonymous]
        //[HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var newUser = new User
                {
                    Username = model.Username,
                    Email = model.Email,
                    Password = model.Password,
                    //PasswordHash = Encoding.UTF8.GetBytes(model.Password),
                    CreatedAt = DateTime.Now
                };

                await _userService.RegisterUser(newUser);

                return RedirectToAction("Login");
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
