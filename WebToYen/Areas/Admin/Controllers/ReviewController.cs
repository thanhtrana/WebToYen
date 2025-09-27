using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    public class ReviewController : Controller
    {

        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _environment;

        public ReviewController(DataContext context, IWebHostEnvironment environment)
        {
            _dataContext = context;
            _environment = environment;
        }
        public async Task<IActionResult> Index()
        {
            var reviews = await _dataContext.Reviews
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return View(reviews);
        }

        [HttpGet]
        public async Task<IActionResult> Search(string keyword)
        {
            var query = _dataContext.Reviews
                .Include(r => r.Product)
                .AsQueryable();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();
                query = query.Where(r =>
                    (!string.IsNullOrEmpty(r.Name) && r.Name.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(r.Email) && r.Email.ToLower().Contains(keyword)) ||
                    (!string.IsNullOrEmpty(r.Content) && r.Content.ToLower().Contains(keyword)) ||
                    (r.Product != null && r.Product.Name.ToLower().Contains(keyword))
                );
            }

            var result = await query
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View("Index", result); // 🔥 Dùng lại view Index
        }




        // Xem chi tiết 1 review
        public async Task<IActionResult> ViewReview(int id)
        {
            var review = await _dataContext.Reviews
                .Include(r => r.Product)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (review == null) return NotFound();

            return View(review);
        }

        // Xóa review
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _dataContext.Reviews.FindAsync(id);
            if (review == null) return NotFound();

            _dataContext.Reviews.Remove(review);
            await _dataContext.SaveChangesAsync();

            TempData["success"] = "Xóa đánh giá thành công.";
            return RedirectToAction(nameof(Index));
        }
    }
}
