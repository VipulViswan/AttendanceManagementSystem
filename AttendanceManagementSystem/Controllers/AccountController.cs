using Microsoft.AspNetCore.Mvc;
using AttendanceManagementSystem.Repositories.Interfaces;
using AttendanceManagementSystem.Models.ViewModels;
using AttendanceManagementSystem.Models.Entities;

namespace AttendanceManagementSystem.Controllers
{
    public class AccountController : Controller
    {
        private readonly IAccountRepository _accountRepository;

        public AccountController(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        // ===================== LOGIN =====================

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            var user = _accountRepository.GetUser(
                model.Username,
                model.Password,
                model.Role
            );

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password";
                return View();
            }

            // ===================== STORE SESSION =====================
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("Role", model.Role);
            HttpContext.Session.SetString("UserId", user.ApplicationUserId.ToString());

            // ===================== ROLE BASED REDIRECT =====================
            if (model.Role == "Admin")
            {
                return RedirectToAction("Dashboard", "Admin");
            }

            return RedirectToAction("Dashboard", "User");
        }

        // ===================== LOGOUT =====================

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        // ===================== REGISTER USER =====================

        // GET: /Account/RegisterUser
        public IActionResult RegisterUser()
        {
            return View();
        }

        // POST: /Account/RegisterUser
        [HttpPost]
        public IActionResult RegisterUser(ApplicationUser user)
        {
            user.UserRoleId = 2; // User
            _accountRepository.RegisterUser(user);

            return RedirectToAction("Login");
        }

        // ===================== REGISTER ADMIN =====================

        // GET: /Account/RegisterAdmin
        public IActionResult RegisterAdmin()
        {
            return View();
        }

        // POST: /Account/RegisterAdmin
        [HttpPost]
        public IActionResult RegisterAdmin(ApplicationUser user)
        {
            user.UserRoleId = 1; // Admin
            _accountRepository.RegisterUser(user);

            return RedirectToAction("Login");
        }
    }
}
