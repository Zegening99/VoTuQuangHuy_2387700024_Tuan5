using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Tuần_5_EntityFramework.Models;

namespace Tuần_5_EntityFramework.Controllers
{
    public class BookController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public BookController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // GET: /Book
        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .OrderBy(b => b.Category!.CategoryName)
                .ThenBy(b => b.Title)
                .ToListAsync();
            return View(books);
        }

        // GET: /Book/Create
        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View(new Book());
        }

        // POST: /Book/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            if (ModelState.IsValid)
            {
                // Xử lý upload ảnh
                if (book.ImageFile != null && book.ImageFile.Length > 0)
                {
                    var imagePath = await SaveImageAsync(book.ImageFile);
                    if (imagePath == null)
                    {
                        ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif, .webp)");
                        await LoadCategoriesAsync();
                        return View(book);
                    }
                    book.ImagePath = imagePath;
                }

                _context.Books.Add(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã thêm sách \"{book.Title}\" thành công!";
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync();
            return View(book);
        }

        // GET: /Book/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book == null) return NotFound();

            await LoadCategoriesAsync(book.CategoryId);
            return View(book);
        }

        // POST: /Book/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.BookId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Xử lý upload ảnh mới
                    if (book.ImageFile != null && book.ImageFile.Length > 0)
                    {
                        var imagePath = await SaveImageAsync(book.ImageFile);
                        if (imagePath == null)
                        {
                            ModelState.AddModelError("ImageFile", "Chỉ chấp nhận file ảnh (.jpg, .jpeg, .png, .gif, .webp)");
                            await LoadCategoriesAsync(book.CategoryId);
                            return View(book);
                        }
                        // Xóa ảnh cũ
                        DeleteOldImage(book.ImagePath);
                        book.ImagePath = imagePath;
                    }

                    _context.Update(book);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = $"Đã cập nhật sách \"{book.Title}\" thành công!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Books.Any(e => e.BookId == id))
                        return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }

            await LoadCategoriesAsync(book.CategoryId);
            return View(book);
        }

        // GET: /Book/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.BookId == id);
            if (book == null) return NotFound();
            return View(book);
        }

        // POST: /Book/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                DeleteOldImage(book.ImagePath);
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
                TempData["Success"] = $"Đã xóa sách \"{book.Title}\" thành công!";
            }
            return RedirectToAction(nameof(Index));
        }

        // ---- Helper methods ----

        private async Task<string?> SaveImageAsync(IFormFile imageFile)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext)) return null;

            var uploadsFolder = Path.Combine(_env.WebRootPath, "ImageBooks");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + ext;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await imageFile.CopyToAsync(stream);

            return "/ImageBooks/" + uniqueFileName;
        }

        private void DeleteOldImage(string? imagePath)
        {
            if (string.IsNullOrEmpty(imagePath)) return;
            var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
            if (System.IO.File.Exists(fullPath))
                System.IO.File.Delete(fullPath);
        }

        private async Task LoadCategoriesAsync(int? selectedId = null)
        {
            var cats = await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync();
            ViewBag.CategoryId = new SelectList(cats, "CategoryId", "CategoryName", selectedId);
        }
    }
}
