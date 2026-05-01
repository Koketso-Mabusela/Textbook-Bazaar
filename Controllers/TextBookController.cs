using last_dance.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

[Authorize]
public class TextbookController : Controller
{
    private readonly ApplicationDbContext _context;

    public TextbookController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string search)
    {
        var books = _context.Textbooks.AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            books = books.Where(b => b.Title.Contains(search));
        }

        return View(books.ToList());
    }

    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Textbook book)
    {
        if (ModelState.IsValid)
        {
            book.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            _context.Textbooks.Add(book);
            _context.SaveChanges();

            return RedirectToAction("Index");
        }
        return View(book);
    }

    public IActionResult Edit(int id)
    {
        var book = _context.Textbooks.Find(id);
        return View(book);
    }

    [HttpPost]
    public IActionResult Edit(Textbook book)
    {
        _context.Update(book);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }

    public IActionResult Delete(int id)
    {
        var book = _context.Textbooks.Find(id);
        _context.Remove(book);
        _context.SaveChanges();
        return RedirectToAction("Index");
    }
}