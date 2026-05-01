
using last_dance.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace last_dance.Controllers
{
    [Authorize]
    public class OfferController : Controller
    {

        private readonly ApplicationDbContext _context;

        public OfferController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public IActionResult Create(int textbookId, decimal amount)
        {
            var offer = new Offer
            {
                TextbookId = textbookId,
                Amount = amount,
                BuyerId = User.FindFirstValue(ClaimTypes.NameIdentifier)
            };

            _context.Offers.Add(offer);
            _context.SaveChanges();

            return RedirectToAction("Index", "Textbook");
        }
            public IActionResult Accept(int id)
        {
            // find offer, update status, save changes
            return RedirectToAction("Index");
        }
    }
}

