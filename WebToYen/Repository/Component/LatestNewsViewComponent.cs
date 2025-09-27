using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.ViewComponents
{
    public class LatestNewsViewComponent : ViewComponent
    {
        private readonly DataContext _context;
        private const int NewsCount = 3; // số bài viết hiển thị trên trang chủ

        public LatestNewsViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var articles = await _context.Articles
                .Include(a => a.Blocks)
                .OrderByDescending(a => a.PublishedAt)
                .Take(NewsCount)
                .ToListAsync();

            return View(articles);
        }
    }
}
