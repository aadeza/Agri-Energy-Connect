/*
    Code Attribution:
    This controller’s structure and practices for managing user access, profiles, 
    and department-specific views were influenced by Tim Corey 
    (YouTube: "IAmTimCorey") who provides comprehensive, real-world tutorials 
    on building secure and maintainable ASP.NET Core applications.

    Link: https://www.youtube.com/c/IAmTimCorey
*/


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PROG7311_PART2.Data;
using PROG7311_PART2.Models;
using System.Collections.Generic;
using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PROG7311_PART2.Helpers;
using System.Linq;
using Microsoft.AspNetCore.Authorization;


namespace PROG7311_PART2.Controllers
{
    [Authorize(Roles = "Employee")]
    public class EmployeeDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject the DbContext
        public EmployeeDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Index
        public IActionResult Index()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "You must be logged in to access the dashboard.";
                return RedirectToAction("Login", "LoginRegister");
            }

            var user = _context.Users.SingleOrDefault(u => u.Username == username);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found. Please log in again.";
                return RedirectToAction("Login", "LoginRegister");
            }

            var employee = _context.Employees.FirstOrDefault(e => e.UserID == user.UserID);
            if (employee == null)
            {
                TempData["ErrorMessage"] = "Employee profile not found.";
                return RedirectToAction("Login", "LoginRegister");
            }

            ViewData["Department"] = employee.Department ?? "Unknown";

            if (!TempData.ContainsKey("LoginSuccess"))
            {
                TempData["LoginSuccess"] = $"Welcome back, {user.Username}!";
            }

            return View("EmployeeDashboard"); // Looks for /Views/EmployeeDashboard/EmployeeDashboard.cshtml
        }

        // GET: /EmployeeDashboard/AgriculturalInsights
        public IActionResult AgriculturalInsights()
        {
            return View();
        }

        // GET: /EmployeeDashboard/SystemDiagnostics
        public IActionResult SystemDiagnostics()
        {
            return View();
        }

        // GET: /EmployeeDashboard/EnergyReports
        public IActionResult EnergyReports()
        {
            return View();
        }

        // GET: /EmployeeDashboard/OutreachAndSupport
        public IActionResult OutreachAndSupport()
        {
            return View();
        }
    }
}
