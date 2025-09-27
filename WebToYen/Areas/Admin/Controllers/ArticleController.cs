using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    [Route("Admin/[controller]/[action]")]

    public class ArticleController : Controller
    {
        private readonly DataContext _context;

        public ArticleController(DataContext context)
        {
            _context = context;
        }

        // GET: AdminArticle/Index
        public async Task<IActionResult> Index()
        {
            var articles = await _context.Articles.OrderByDescending(a => a.PublishedAt).ToListAsync();
            return View(articles);
        }


        [HttpGet]
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                TempData["warning"] = "Vui lòng nhập từ khóa để tìm kiếm bài viết.";
                return RedirectToAction(nameof(Index));
            }

            keyword = keyword.Trim().ToLower();

            var query = _context.Articles
                .Include(a => a.Blocks)
                .AsQueryable();

            query = query.Where(a =>
                (!string.IsNullOrEmpty(a.Title) && a.Title.ToLower().Contains(keyword)) ||
                (!string.IsNullOrEmpty(a.Intro) && a.Intro.ToLower().Contains(keyword)) ||
                (!string.IsNullOrEmpty(a.Author) && a.Author.ToLower().Contains(keyword)) ||
                (!string.IsNullOrEmpty(a.Category) && a.Category.ToLower().Contains(keyword)) ||
                (a.Blocks != null && a.Blocks.Any(b => !string.IsNullOrEmpty(b.Paragraph) && b.Paragraph.ToLower().Contains(keyword)))
            );

            var results = await query
                .OrderByDescending(a => a.PublishedAt)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View("SearchResult", results); // View riêng: SearchResult.cshtml
        }


        // GET: AdminArticle/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var article = await _context.Articles.Include(a => a.Blocks).FirstOrDefaultAsync(a => a.Id == id);
            if (article == null) return NotFound();

            return View(article);
        }

        // GET: AdminArticle/Create
        public IActionResult Create()
        {
            return View(new Article { Blocks = new List<ArticleBlock>() });
        }

        // POST: AdminArticle/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article article)
        {
            if (ModelState.IsValid)
            {
                article.PublishedAt = article.PublishedAt == default ? DateTime.Now : article.PublishedAt;

                // Xử lý file upload cho từng block
                if (article.Blocks != null)
                {
                    foreach (var block in article.Blocks)
                    {
                        if (block.ImageFile != null && block.ImageFile.Length > 0)
                        {
                            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/articles");
                            Directory.CreateDirectory(uploadsFolder); // đảm bảo folder tồn tại

                            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(block.ImageFile.FileName);
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await block.ImageFile.CopyToAsync(fileStream);
                            }

                            block.ImageUrl = "/media/articles/" + uniqueFileName; // lưu đường dẫn dùng trong view
                        }
                    }
                }

                _context.Add(article);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }


        // GET: AdminArticle/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _context.Articles.Include(a => a.Blocks).FirstOrDefaultAsync(a => a.Id == id);
            if (article == null) return NotFound();

            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Article article)
        {
            if (id != article.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Lấy các block cũ từ DB
                    var existingBlocks = _context.ArticleBlocks.Where(b => b.ArticleId == id).ToList();

                    // Xử lý block mới từ form
                    foreach (var block in article.Blocks)
                    {
                        // Tìm block cũ tương ứng nếu có Id
                        var oldBlock = existingBlocks.FirstOrDefault(b => b.Id == block.Id);

                        if (block.ImageFile != null && block.ImageFile.Length > 0)
                        {
                            // Nếu có ảnh mới upload thì xóa ảnh cũ
                            if (oldBlock != null && !string.IsNullOrEmpty(oldBlock.ImageUrl))
                            {
                                string oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", oldBlock.ImageUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                                if (System.IO.File.Exists(oldFilePath))
                                {
                                    System.IO.File.Delete(oldFilePath);
                                }
                            }

                            // Lưu ảnh mới
                            string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/media/articles");
                            Directory.CreateDirectory(uploadsFolder);

                            string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(block.ImageFile.FileName);
                            string filePath = Path.Combine(uploadsFolder, uniqueFileName);

                            using (var fileStream = new FileStream(filePath, FileMode.Create))
                            {
                                await block.ImageFile.CopyToAsync(fileStream);
                            }

                            block.ImageUrl = "/media/articles/" + uniqueFileName;
                        }
                        else if (oldBlock != null)
                        {
                            // Không upload ảnh mới thì giữ nguyên ảnh cũ
                            block.ImageUrl = oldBlock.ImageUrl;
                        }

                        block.ArticleId = id;

                        if (oldBlock != null)
                        {
                            // Xóa block cũ để thay bằng block mới
                            _context.ArticleBlocks.Remove(oldBlock);
                        }

                        _context.ArticleBlocks.Add(block);
                    }

                    // Cập nhật thông tin bài viết
                    _context.Update(article);

                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ArticleExists(article.Id))
                        return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(article);
        }


        // GET: AdminArticle/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var article = await _context.Articles.FirstOrDefaultAsync(a => a.Id == id);
            if (article == null) return NotFound();

            return View(article);
        }

        // POST: AdminArticle/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var article = await _context.Articles.Include(a => a.Blocks).FirstOrDefaultAsync(a => a.Id == id);
            if (article != null)
            {
                _context.ArticleBlocks.RemoveRange(article.Blocks); // Xóa các blocks trước
                _context.Articles.Remove(article); // Xóa bài viết
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ArticleExists(int id) => _context.Articles.Any(e => e.Id == id);
    }
}
