using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Controllers
{
    public class ArticleController : Controller
    {
        private readonly DataContext _context;
        private const int PageSize = 6;

        public ArticleController(DataContext context)
        {
            _context = context;
        }

        // Danh sách bài viết
        public async Task<IActionResult> Index(string? search, int page = 1)
        {
            var query = _context.Articles.Include(a => a.Blocks).AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(a =>
                    a.Title.Contains(search) ||
                    a.Intro.Contains(search) ||
                    a.Author.Contains(search) ||
                    a.Category.Contains(search) ||
                    a.Blocks.Any(b => b.Paragraph.Contains(search) || b.Caption.Contains(search))
                );
            }

            int totalItems = await query.CountAsync();
            int totalPages = (int)Math.Ceiling(totalItems / (double)PageSize);

            var articles = await query
                .OrderByDescending(a => a.PublishedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.Search = search;

            return View(articles);
        }

        // Chi tiết bài viết
        public async Task<IActionResult> Detail(int id)
        {
            var article = await _context.Articles
                .Include(a => a.Blocks)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (article == null) return NotFound();

            // Lấy bài viết trước (PublishedAt < bài hiện tại)
            var prevArticle = await _context.Articles
                .Where(a => a.PublishedAt < article.PublishedAt)
                .OrderByDescending(a => a.PublishedAt)
                .FirstOrDefaultAsync();

            // Lấy bài viết tiếp theo (PublishedAt > bài hiện tại)
            var nextArticle = await _context.Articles
                .Where(a => a.PublishedAt > article.PublishedAt)
                .OrderBy(a => a.PublishedAt)
                .FirstOrDefaultAsync();

            ViewBag.PrevArticle = prevArticle;
            ViewBag.NextArticle = nextArticle;

            return View(article);
        }


    }
}
