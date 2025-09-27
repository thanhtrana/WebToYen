using Microsoft.AspNetCore.Mvc;
using WebToYen.Models;
using WebToYen.Repository;
using Microsoft.EntityFrameworkCore;

namespace WebToYen.ViewComponents
{
    public class FooterLinkViewComponent : ViewComponent
    {
        private readonly DataContext _context;

        public FooterLinkViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy tất cả footer link, có thể thêm Group nếu muốn phân nhóm
            var links = await _context.FooterLinks
                                      .OrderBy(l => l.Order)
                                      .ToListAsync();

            return View(links);
        }
    }
}
