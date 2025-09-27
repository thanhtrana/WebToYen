using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.ViewComponents
{
    public class FooterViewComponent : ViewComponent
    {
        private readonly DataContext _context;

        public FooterViewComponent(DataContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            // Lấy thông tin công ty kèm theo tất cả chi nhánh
            var company = await _context.CompanyInfos
                .Include(c => c.Stores)
                .FirstOrDefaultAsync();

            return View(company);
        }
    }
}
