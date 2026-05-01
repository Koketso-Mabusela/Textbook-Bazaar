using last_dance.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace last_dance.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Users()
        {
            return View(_context.Users.ToList());
        }

        public IActionResult DeleteListing(int id)
        {
            var book = _context.Textbooks.Find(id);
            _context.Remove(book);
            _context.SaveChanges();

            return RedirectToAction("Index", "Textbook");
        }
    }
}
