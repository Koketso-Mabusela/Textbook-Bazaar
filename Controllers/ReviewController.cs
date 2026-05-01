using last_dance.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace last_dance.Controllers
{
    [Authorize]
    public class ReviewController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReviewController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(int rating, string comment, string reviewedUserId)
        {
            var review = new Review
            {
                Rating = rating,
                Comment = comment,
                ReviewerId = User.FindFirstValue(ClaimTypes.NameIdentifier),
                ReviewedUserId = reviewedUserId
            };

            _context.Reviews.Add(review);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}
