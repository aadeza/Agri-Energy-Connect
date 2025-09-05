/*
    Code Attribution:
    This controller’s structure and logic for managing users, products, and farmer profiles
    were influenced by tutorials and patterns demonstrated by Les Jackson 
    (YouTube: "Les Jackson") who provides clear, practical examples on ASP.NET Core 
    MVC development with Entity Framework Core.

    Link: https://www.youtube.com/c/LesJacksonDev
*/


using Microsoft.AspNetCore.Mvc;
using PROG7311_PART2.Data;
using PROG7311_PART2.Models;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using PROG7311_PART2.Data;
using PROG7311_PART2.Models;
using System.Linq;
using PROG7311_PART2.Helpers;
using Microsoft.EntityFrameworkCore;

namespace PROG7311_PART2.Controllers
{
    public class FarmerDashboardController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Inject the database context
        public FarmerDashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /FarmerDashboard
        public IActionResult Index()
        {
            return View("FarmerDashboard");
        }

        // GET: /FarmerDashboard/AddProduct
        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] // Ensure security if enabled
        public IActionResult AddProduct(Product product)
        {
            // ✅ Step 1: Check Model Validation
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = "Invalid input: " + string.Join(", ", errors);
                Console.WriteLine($"❌ Model validation failed: {string.Join(", ", errors)}");
                return View(product);
            }

            // ✅ Step 2: Get Logged-in User
            var username = User.Identity?.Name;
            Console.WriteLine($"🔍 Logged-in username: {username}");

            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "You must be logged in to add a product.";
                Console.WriteLine("❌ No logged-in user detected.");
                return RedirectToAction("Login", "LoginRegister");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);

            if (user == null)
            {
                TempData["ErrorMessage"] = "You must be logged in to add a product.";
                Console.WriteLine("❌ User not found in database.");
                return RedirectToAction("Login", "LoginRegister");
            }

            // ✅ Step 3: Find the Farmer Linked to the User
            var farmer = _context.Farmers.FirstOrDefault(f => f.UserID == user.UserID);

            if (farmer == null)
            {
                TempData["ErrorMessage"] = "Farmer profile not found.";
                Console.WriteLine($"❌ Farmer profile not found for UserID: {user.UserID}");
                return RedirectToAction("Login", "LoginRegister");
            }

            // ✅ Step 4: Assign FarmerID and Farmer Object to Product
            product.FarmerID = farmer.FarmerID;
            product.Farmer = farmer; // 🔥 Fix: Explicitly set the Farmer object
            Console.WriteLine($"✅ FarmerID assigned: {product.FarmerID}");

            try
            {
                // ✅ Step 5: Save Product to Database
                _context.Products.Add(product);
                _context.SaveChanges();
                Console.WriteLine("✅ Product successfully saved to database.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error saving product: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while saving the product.";
                return View(product);
            }

            // ✅ Step 6: Redirect with Success Message
            TempData["SuccessMessage"] = "Product added successfully!";
            return RedirectToAction("Index");
        }

        // GET: /FarmerDashboard/ManageProfile
        public IActionResult ManageProfile()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "You must be logged in to manage your profile.";
                return RedirectToAction("Login", "LoginRegister");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction("Login", "LoginRegister");
            }

            var farmer = _context.Farmers.FirstOrDefault(f => f.UserID == user.UserID);
            if (farmer == null)
            {
                TempData["ErrorMessage"] = "Farmer profile not found.";
                return RedirectToAction("Login", "LoginRegister");
            }

            // Fetch farmer's products
            var products = _context.Products.Where(p => p.FarmerID == farmer.FarmerID).ToList();

            // Pass farmer details to the view (using correct property names)
            ViewBag.FarmerName = farmer.FullName; // 🔥 Fix: Use FullName instead of Name
            ViewBag.FarmerNumber = farmer.ContactNumber; // 🔥 Fix: Use ContactNumber instead of Email
            ViewBag.FarmerLocation = farmer.Location;

            return View(products);
        }

        [HttpGet]
        public IActionResult EditProfile()
        {
            var username = User.Identity?.Name;
            if (string.IsNullOrEmpty(username))
            {
                TempData["ErrorMessage"] = "You must be logged in to edit your profile.";
                return RedirectToAction("Login", "LoginRegister");
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username);
            var farmer = _context.Farmers.FirstOrDefault(f => f.UserID == user.UserID);

            if (farmer == null)
            {
                TempData["ErrorMessage"] = "Farmer profile not found.";
                return RedirectToAction("ManageProfile");
            }

            return View("EditProfile", farmer); // 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(Farmer farmer)
        {
            var existingFarmer = _context.Farmers.FirstOrDefault(f => f.FarmerID == farmer.FarmerID);
            if (existingFarmer == null)
            {
                TempData["ErrorMessage"] = "Farmer profile not found.";
                return RedirectToAction("ManageProfile");
            }

            // 🔥 Fix: Update the existing farmer's details
            existingFarmer.FullName = farmer.FullName;
            existingFarmer.Location = farmer.Location;
            existingFarmer.ContactNumber = farmer.ContactNumber;

            try
            {
                _context.SaveChanges(); // 🔥 Fix: Ensure changes are saved to the database
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error updating profile: {ex.Message}");
                TempData["ErrorMessage"] = "An error occurred while updating the profile.";
            }

            return RedirectToAction("ManageProfile");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("ManageProfile");
            }

            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product product)
        {
            var existingProduct = _context.Products.FirstOrDefault(p => p.ProductID == product.ProductID);
            if (existingProduct == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("ManageProfile");
            }

            existingProduct.ProductName = product.ProductName;
            existingProduct.Category = product.Category;
            existingProduct.ProductionDate = product.ProductionDate;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Product updated successfully!";
            return RedirectToAction("ManageProfile");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductID == id);
            if (product == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("ManageProfile");
            }

            _context.Products.Remove(product);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Product deleted successfully!";
            return RedirectToAction("ManageProfile");
        }

        // GET: /FarmerDashboard/SalesPerformance
        public IActionResult SalesPerformance()
        {
            return View();
        }

        // GET: /Farmer/Add
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Add(Farmer farmer)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                TempData["ErrorMessage"] = "Invalid input: " + string.Join(", ", errors);
                return View(farmer);
            }

            try
            {
                // 🔥 Step 1: Create a new User record
                var newUser = new User
                {
                    Username = farmer.FullName.Replace(" ", "").ToLower() + DateTime.Now.Ticks, // Generate a unique username
                    PasswordHash = PasswordHelper.HashPassword("defaultpassword"), // Hash the password
                    Role = "Farmer"
                };

                _context.Users.Add(newUser);
                _context.SaveChanges(); // EF will auto-assign UserID

                // 🔥 Step 2: Create a new Farmer record linked to the new User
                farmer.UserID = newUser.UserID; // Link to the newly created User
                _context.Farmers.Add(farmer);
                _context.SaveChanges(); // EF will auto-assign FarmerID

                // 🔥 Step 3: Store success message in TempData
                TempData["SuccessMessage"] = "Farmer added successfully!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"An error occurred while adding the farmer: {ex.Message}";
                return View(farmer);
            }

            return RedirectToAction("Index", "EmployeeDashboard"); // ✅ Redirects to Employee Dashboard
        }

        public IActionResult Products()
        {
            var farmers = _context.Farmers.Include(f => f.Products).ToList();
            return View(farmers);
        }

        public IActionResult FilterProducts(string filterType, string filterValue, string sortOrder)
        {
            var products = _context.Products.Include(p => p.Farmer).AsQueryable();

            // 🔥 Apply filters based on selected type
            if (!string.IsNullOrEmpty(filterValue))
            {
                switch (filterType)
                {
                    case "name":
                        products = products.Where(p => p.ProductName.Contains(filterValue));
                        break;
                    case "category":
                        products = products.Where(p => p.Category == filterValue);
                        break;
                    case "date":
                        if (DateTime.TryParse(filterValue, out DateTime parsedDate))
                        {
                            products = products.Where(p => p.ProductionDate.Date == parsedDate.Date);
                        }
                        break;
                }
            }

            // 🔥 Apply sorting
            products = sortOrder == "desc"
                ? products.OrderByDescending(p => p.ProductionDate)
                : products.OrderBy(p => p.ProductionDate);

            return View(products.ToList());
        }
    }
}
