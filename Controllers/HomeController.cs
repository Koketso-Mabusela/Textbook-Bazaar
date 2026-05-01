using last_dance.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace last_dance.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var textbooks = _context.Textbooks.ToList();
            return View(textbooks);
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
