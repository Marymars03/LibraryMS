using LibraryMS.Data;
using LibraryMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryMS.Controllers
{
    [Authorize]
    public class BooksController : Controller
    {
        private readonly LibraryDbContext _db;
        private readonly IWebHostEnvironment _env;

        public BooksController(LibraryDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index(string? search)
        {
            var books = _db.Books.AsQueryable();
            if (!string.IsNullOrEmpty(search))
                books = books.Where(b => b.Title.Contains(search) || b.Author.Contains(search));
            return View(books.ToList());
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create() => View();

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(Book book, IFormFile? coverImage)
        {
            if (!ModelState.IsValid) return View(book);

            if (coverImage != null && coverImage.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(coverImage.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "covers", fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await coverImage.CopyToAsync(stream);
                book.CoverUrl = "/covers/" + fileName;
            }

            book.Available = book.Quantity;
            _db.Books.Add(book);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Edit(int id)
        {
            var book = _db.Books.Find(id);
            if (book == null) return NotFound();
            return View(book);
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(Book book, IFormFile? coverImage)
        {
            if (!ModelState.IsValid) return View(book);

            if (coverImage != null && coverImage.Length > 0)
            {
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(coverImage.FileName);
                var filePath = Path.Combine(_env.WebRootPath, "covers", fileName);
                using var stream = new FileStream(filePath, FileMode.Create);
                await coverImage.CopyToAsync(stream);
                book.CoverUrl = "/covers/" + fileName;
            }

            _db.Books.Update(book);
            _db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, Authorize(Roles = "Admin")]
        public IActionResult Delete(int id)
        {
            var book = _db.Books.Find(id);
            if (book != null)
            {
                _db.Books.Remove(book);
                _db.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}