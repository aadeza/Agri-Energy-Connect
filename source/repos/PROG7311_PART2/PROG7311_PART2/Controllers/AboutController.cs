using Microsoft.AspNetCore.Mvc;

namespace PROG7311_PART2.Controllers
{
    public class AboutController : Controller
    {
        // GET: About
        public IActionResult Index()
        {
            return View();
        }
    }
}

