using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    [Route("Admin/[controller]/[action]")]
    public class BannerController : Controller
    {
        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _environment;


        public BannerController(DataContext context, IWebHostEnvironment environment)
        {
            _dataContext = context;
            _environment = environment;



        }
        public async Task<IActionResult> Index()
        {
            return View(await _dataContext.Banners.OrderByDescending(p => p.BannerId).ToListAsync());
        }


        // BannerController.cs
        [HttpGet]
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return RedirectToAction("Index");
            }

            keyword = keyword.Trim();

            var results = await _dataContext.Banners
                .Where(b => b.BannerName.Contains(keyword))
                .OrderByDescending(b => b.BannerId)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View("Search", results); // Sử dụng view riêng: Search.cshtml
        }


        [HttpGet]
        public IActionResult Create()
        {

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Banner banner, List<IFormFile> ImageUploads)
        {
            if (ModelState.IsValid)
            {
                if (ImageUploads != null && ImageUploads.Any())
                {
                    string uploadsDir = Path.Combine(_environment.WebRootPath, "media/banners");
                    string imageName = "";

                    foreach (var file in ImageUploads)
                    {
                        if (file != null && file.Length > 0)
                        {
                            imageName = Guid.NewGuid().ToString() + "_" + file.FileName;
                            string filePath = Path.Combine(uploadsDir, imageName);

                            using (var fs = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fs);
                            }
                        }
                    }

                    // ✅ Gán tên ảnh vào model
                    banner.Image = imageName;
                }
                else
                {
                    // Nếu không có ảnh được upload, gán ảnh mặc định
                    banner.Image = "noname.jpg";
                }

                _dataContext.Banners.Add(banner);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Thêm banner thành công!";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Có lỗi xảy ra khi thêm banner.";
            return View(banner);
        }



        [Route("Edit")]
        public async Task<IActionResult> Edit(int id)
        {
            Banner banner = await _dataContext.Banners.FindAsync(id);
            

            return View(banner);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Edit")]
        public async Task<IActionResult> Edit(Banner banner, List<IFormFile> ImageUploads)
        {
            var banner_existed = await _dataContext.Banners.FindAsync(banner.BannerId);
            if (banner_existed == null)
            {
                TempData["error"] = "Không tìm thấy banner.";
                return RedirectToAction("Index");
            }

            if (ModelState.IsValid)
            {
                // Nếu có ảnh mới được upload
                if (ImageUploads != null && ImageUploads.Any())
                {
                    string uploadsDir = Path.Combine(_environment.WebRootPath, "media/banners");

                    foreach (var file in ImageUploads)
                    {
                        if (file != null && file.Length > 0)
                        {
                            // Tạo tên file duy nhất
                            string imageName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                            string filePath = Path.Combine(uploadsDir, imageName);

                            // Tạo thư mục nếu chưa tồn tại
                            if (!Directory.Exists(uploadsDir))
                            {
                                Directory.CreateDirectory(uploadsDir);
                            }

                            // Lưu file
                            using (var fs = new FileStream(filePath, FileMode.Create))
                            {
                                await file.CopyToAsync(fs);
                            }

                            // Gán tên ảnh vào banner
                            banner_existed.Image = imageName;
                        }
                    }
                }

                // Cập nhật các trường còn lại
                banner_existed.BannerName = banner.BannerName;
                banner_existed.Status = banner.Status;

                // Cập nhật cơ sở dữ liệu
                _dataContext.Banners.Update(banner_existed);
                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Cập nhật banner thành công!";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Có lỗi xảy ra khi cập nhật banner.";
            return View(banner);
        }

        [Route("Delete")]
        public async Task<IActionResult> Delete(int id)
        {
            var banner = await _dataContext.Banners.FirstOrDefaultAsync(b => b.BannerId == id);

            if (banner == null)
            {
                return NotFound();
            }

            // Nếu ảnh không phải là ảnh mặc định, thì xóa ảnh vật lý
            if (!string.Equals(banner.Image, "noname.jpg", StringComparison.OrdinalIgnoreCase))
            {
                string uploadsDir = Path.Combine(_environment.WebRootPath, "media/banners");
                string imagePath = Path.Combine(uploadsDir, banner.Image);

                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            // Xóa banner khỏi CSDL
            _dataContext.Banners.Remove(banner);
            await _dataContext.SaveChangesAsync();

            TempData["error"] = "Banner đã được xóa.";
            return RedirectToAction("Index");
        }

    }
}
