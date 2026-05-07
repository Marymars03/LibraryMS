using LibraryMS.Data;
using LibraryMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Controllers
{
    [Authorize]
    public class BorrowController : Controller
    {
        private readonly LibraryDbContext _db;
        private readonly UserManager<IdentityUser> _userManager;

        public BorrowController(LibraryDbContext db, UserManager<IdentityUser> userManager)
        {
            _db = db;
            _userManager = userManager;
        }

        [HttpPost]
        public async Task<IActionResult> Borrow(int bookId)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                TempData["Error"] = "Debug: User is null - not logged in.";
                return RedirectToAction("Index", "Books");
            }

            var book = await _db.Books.FindAsync(bookId);

            if (book == null)
            {
                TempData["Error"] = $"Debug: Book with ID {bookId} not found.";
                return RedirectToAction("Index", "Books");
            }

            if (book.Available <= 0)
            {
                TempData["Error"] = $"Debug: Book found but Available = {book.Available}";
                return RedirectToAction("Index", "Books");
            }

            var alreadyBorrowed = await _db.BorrowRecords
                .AnyAsync(b => b.BookId == bookId && b.UserId == user.Id && !b.ReturnedAt.HasValue);

            if (alreadyBorrowed)
            {
                TempData["Error"] = "You have already borrowed this book.";
                return RedirectToAction("Index", "Books");
            }

            var record = new BorrowRecord
            {
                UserId = user.Id,
                UserEmail = user.Email!,
                BookId = bookId,
                BorrowedAt = DateTime.Now,
                DueAt = DateTime.Now.AddDays(14)
            };

            book.Available--;
            _db.BorrowRecords.Add(record);
            await _db.SaveChangesAsync();

            TempData["Success"] = $"You have borrowed '{book.Title}'. Due in 14 days.";
            return RedirectToAction("Index", "Books");
        }



        [HttpPost]
        public async Task<IActionResult> Return(int recordId)
        {
            var user = await _userManager.GetUserAsync(User);
            var record = await _db.BorrowRecords
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == recordId && b.UserId == user!.Id);

            if (record == null)
                return NotFound();

            record.ReturnedAt = DateTime.Now;
            record.Book.Available++;
            await _db.SaveChangesAsync();

            TempData[$"Success_{user.Id}"] = $"You have returned '{record.Book.Title}'.";
            return RedirectToAction("MyBorrows");
        }

        public async Task<IActionResult> MyBorrows()
        {
            var user = await _userManager.GetUserAsync(User);
            var records = await _db.BorrowRecords
                .Include(b => b.Book)
                .Where(b => b.UserId == user!.Id)
                .OrderByDescending(b => b.BorrowedAt)
                .ToListAsync();

            return View(records);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Monitor()
        {
            var records = await _db.BorrowRecords
                .Include(b => b.Book)
                .OrderByDescending(b => b.BorrowedAt)
                .ToListAsync();

            return View(records);
        }
    }
}