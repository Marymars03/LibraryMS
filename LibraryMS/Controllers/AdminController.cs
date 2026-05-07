using LibraryMS.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly LibraryDbContext _db;

        public AdminController(UserManager<IdentityUser> userManager, LibraryDbContext db)
        {
            _userManager = userManager;
            _db = db;
        }

        public IActionResult Dashboard()
        {
            var allUsers = _userManager.Users.ToList();
            var allBooks = _db.Books.ToList();
            var allBorrows = _db.BorrowRecords
                .Include(b => b.Book)
                .OrderByDescending(b => b.BorrowedAt)
                .ToList();

            ViewBag.TotalBooks = allBooks.Count;
            ViewBag.TotalUsers = allUsers.Count;
            ViewBag.TotalBorrows = allBorrows.Count;
            ViewBag.ActiveBorrows = allBorrows.Count(b => !b.ReturnedAt.HasValue);
            ViewBag.Books = allBooks;
            ViewBag.Users = allUsers;
            ViewBag.BorrowRecords = allBorrows;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user != null)
                await _userManager.DeleteAsync(user);
            return RedirectToAction(nameof(Dashboard));
        }
    }
}