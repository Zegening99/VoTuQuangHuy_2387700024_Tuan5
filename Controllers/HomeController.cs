using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tuần_5_EntityFramework.Models;

namespace Tuần_5_EntityFramework.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: / hoặc /Home/Index?categoryId=...
        public async Task<IActionResult> Index(int? categoryId)
        {
            // Lấy tất cả chủ đề kèm số lượng sách
            var categories = await _context.Categories
                .Include(c => c.Books)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            // Lấy sách theo chủ đề (hoặc tất cả)
            IQueryable<Book> booksQuery = _context.Books
                .Include(b => b.Category);

            if (categoryId.HasValue && categoryId > 0)
            {
                booksQuery = booksQuery.Where(b => b.CategoryId == categoryId);
            }

            var books = await booksQuery.OrderBy(b => b.Title).ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = categoryId ?? 0;
            ViewBag.TotalBooks = await _context.Books.CountAsync();

            return View(books);
        }

        // GET: /Home/Detail/5
        public async Task<IActionResult> Detail(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.BookId == id);

            if (book == null)
                return NotFound();

            var categories = await _context.Categories
                .Include(c => c.Books)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            ViewBag.Categories = categories;
            ViewBag.SelectedCategoryId = book.CategoryId;

            return View(book);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
