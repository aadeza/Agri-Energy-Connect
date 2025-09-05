/*
    Code Attribution:
    Portions of the login, registration, and authentication logic in this controller
    were guided by tutorials from Tim Corey (YouTube: IAmTimCorey), who provides 
    educational content on building secure and well-structured ASP.NET Core applications.

    Link: https://www.youtube.com/c/IAmTimCorey
*/


using Microsoft.AspNetCore.Mvc;
using PROG7311_PART2.Data;
using Microsoft.EntityFrameworkCore;
using PROG7311_PART2.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PROG7311_PART2.Helpers;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;


namespace PROG7311_PART2.Controllers
{
    public class LoginRegisterController : Controller
    {
        private readonly ApplicationDbContext _context;

        public LoginRegisterController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Login
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Login
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);
            if (user != null && PasswordHelper.VerifyPassword(model.Password, user.PasswordHash))
            {
                // 1) Sign in with cookies
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.Username),
                    new Claim(ClaimTypes.Role, user.Role)
                };
                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                // 2) Success message
                TempData["LoginSuccess"] = $"Welcome back, {user.Username}!";

                // 3) Redirect based on role
                return user.Role switch
                {
                    "Farmer" => RedirectToAction("Index", "FarmerDashboard"),
                    "Employee" => RedirectToAction("Index", "EmployeeDashboard"),
                    _ => RedirectToAction("Index", "Home")
                };
            }

            ModelState.AddModelError(string.Empty, "Invalid username or password.");
            return View(model);
        }

        // GET: /Register
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public IActionResult Register(RegisterViewModel model)
        {
            // Conditional validation
            ModelState.Remove(nameof(model.Location));
            ModelState.Remove(nameof(model.ContactNumber));
            ModelState.Remove(nameof(model.Department));

            if (model.Role == "Farmer")
            {
                if (string.IsNullOrWhiteSpace(model.Location))
                    ModelState.AddModelError(nameof(model.Location), "Please select a province.");
                if (string.IsNullOrWhiteSpace(model.ContactNumber))
                    ModelState.AddModelError(nameof(model.ContactNumber), "Please enter a contact number.");
            }
            else if (model.Role == "Employee")
            {
                if (string.IsNullOrWhiteSpace(model.Department))
                    ModelState.AddModelError(nameof(model.Department), "Please select a department.");
            }

            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.Username == model.Username))
            {
                ModelState.AddModelError(string.Empty, "Username already taken.");
                return View(model);
            }

            var user = new User
            {
                Username = model.Username,
                PasswordHash = PasswordHelper.HashPassword(model.Password),
                Role = model.Role
            };

            _context.Users.Add(user);
            _context.SaveChanges(); // ✅ Fix: Ensure UserID is assigned before creating Farmer/Employee

            if (model.Role == "Farmer")
            {
                var farmer = new Farmer
                {
                    UserID = user.UserID, // ✅ Link to the newly created User
                    FullName = model.FullName,
                    Location = model.Location,
                    ContactNumber = model.ContactNumber
                };
                _context.Farmers.Add(farmer);
                _context.SaveChanges(); // ✅ Fix: Ensure Farmer is saved immediately
            }
            else
            {
                var employee = new Employee
                {
                    UserID = user.UserID,
                    FullName = model.FullName,
                    Department = model.Department
                };
                _context.Employees.Add(employee);
                _context.SaveChanges(); // ✅ Fix: Ensure Employee is saved immediately
            }

            TempData["SuccessMessage"] = "Registration successful! You can now log in.";
            return RedirectToAction(nameof(Login));
        }
    }
}