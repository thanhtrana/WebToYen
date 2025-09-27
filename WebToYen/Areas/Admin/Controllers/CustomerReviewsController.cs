using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    [Route("Admin/[controller]/[action]")]

    public class CustomerReviewsController : Controller
    {
        private readonly DataContext _dataContext;

        public CustomerReviewsController(DataContext context)
        {
            _dataContext = context;
        }
        // GET: Admin/CustomerReviews
        public async Task<IActionResult> Index()
        {
            var reviews = await _dataContext.CustomerReviews.OrderByDescending(r => r.CreatedAt).ToListAsync();
            return View(reviews);
        }


        // GET: Admin/CustomerReviews/Create
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CustomerReview review, IFormFile ImageFile)
        {
            if (ModelState.IsValid)
            {
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    // Tạo đường dẫn thư mục
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/customerreviews");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Tạo tên file duy nhất
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    // Lưu đường dẫn cho ImageUrl
                    review.ImageUrl = "/media/customerreviews/" + uniqueFileName;
                }

                review.CreatedAt = DateTime.Now;
                _dataContext.CustomerReviews.Add(review);
                await _dataContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(review);
        }



        // GET: Admin/CustomerReviews/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var review = await _dataContext.CustomerReviews.FindAsync(id);
            if (review == null) return NotFound();
            return View(review);
        }

        // POST: Admin/CustomerReviews/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CustomerReview review, IFormFile ImageFile)
        {
            if (id != review.Id) return NotFound();

            if (ModelState.IsValid)
            {
                var existingReview = await _dataContext.CustomerReviews.AsNoTracking()
                    .FirstOrDefaultAsync(r => r.Id == id);

                if (existingReview == null) return NotFound();

                // Nếu có upload ảnh mới
                if (ImageFile != null && ImageFile.Length > 0)
                {
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/customerreviews");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    // Xóa ảnh cũ (nếu có)
                    if (!string.IsNullOrEmpty(existingReview.ImageUrl))
                    {
                        var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", existingReview.ImageUrl.TrimStart('/'));
                        if (System.IO.File.Exists(oldFilePath))
                        {
                            System.IO.File.Delete(oldFilePath);
                        }
                    }

                    // Tạo tên file mới
                    var uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);
                    var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await ImageFile.CopyToAsync(stream);
                    }

                    review.ImageUrl = "/media/customerreviews/" + uniqueFileName;
                }
                else
                {
                    // Giữ nguyên ảnh cũ
                    review.ImageUrl = existingReview.ImageUrl;
                }

                review.CreatedAt = existingReview.CreatedAt; // giữ nguyên ngày tạo
                _dataContext.CustomerReviews.Update(review);
                await _dataContext.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(review);
        }



        // GET: Admin/CustomerReviews/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var review = await _dataContext.CustomerReviews.FindAsync(id);
            if (review == null) return NotFound();
            return View(review);
        }

        // POST: Admin/CustomerReviews/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var review = await _dataContext.CustomerReviews.FindAsync(id);
            if (review != null)
            {
                _dataContext.CustomerReviews.Remove(review);
                await _dataContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }



    }
}
