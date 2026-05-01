using last_dance.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace last_dance.Controllers
{
    [Authorize]
    public class TransactionController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TransactionController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Complete(int id)
        {
            var transaction = _context.Transactions.Find(id);
            transaction.IsCompleted = true;

            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }
    }
}
