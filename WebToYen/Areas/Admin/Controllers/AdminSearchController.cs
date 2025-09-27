using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Areas.Admin.Models;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminSearchController : Controller
    {
        private readonly DataContext _context;

        public AdminSearchController(DataContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return View(new AdminSearchViewModel());

            searchTerm = searchTerm.Trim();

            // Kiểm tra nếu searchTerm là số nguyên
            bool isLong = long.TryParse(searchTerm, out long searchLong);

            // Khởi tạo ViewModel
            var model = new AdminSearchViewModel
            {
                // Users
                Users = await _context.Users
                    .Where(u => u.UserName.Contains(searchTerm) ||
                                u.Email.Contains(searchTerm) ||
                                (isLong && u.Id.Contains(searchTerm))) // chỉ tìm theo string Id
                    .ToListAsync(),

                // Roles
                Roles = await _context.Roles
                    .Where(r => r.Name.Contains(searchTerm))
                    .ToListAsync(),

                // Products
                Products = await _context.Products
                    .Where(p => p.Name.Contains(searchTerm) ||
                                p.Description.Contains(searchTerm) ||
                                (isLong && p.ProductId == searchLong) ||
                                p.Price.ToString().Contains(searchTerm)) // decimal ToString ok
                    .ToListAsync(),

                // Categories
                Categories = await _context.Categories
                    .Where(c => c.Name.Contains(searchTerm) ||
                                (isLong && c.ParentId != null && c.ParentId == searchLong))
                    .ToListAsync(),

                // Orders
                Orders = await _context.Orders
                    .Where(o => o.OrderCode.Contains(searchTerm) ||
                                o.FullName.Contains(searchTerm) ||
                                o.UserEmail.Contains(searchTerm) ||
                                o.Phone.Contains(searchTerm) ||
                                (isLong && o.OrderId == searchLong))
                    .ToListAsync(),

                // CustomerReviews
                CustomerReviews = await _context.CustomerReviews
                    .Where(c => c.Name.Contains(searchTerm) ||
                                c.Content.Contains(searchTerm))
                    .ToListAsync(),

                // Reviews
                Reviews = await _context.Reviews
                    .Where(r => r.Name.Contains(searchTerm) ||
                                r.Content.Contains(searchTerm))
                    .ToListAsync(),

                // Promotions
                Promotions = await _context.Promotions
                    .Where(c => c.Code.Contains(searchTerm) ||
                                c.Description.Contains(searchTerm))
                    .ToListAsync(),

                // Subscribers
                Subscribers = await _context.Subscribers
                    .Where(s => s.Email.Contains(searchTerm))
                    .ToListAsync(),

                // Contacts
                Contacts = await _context.Contacts
                    .Where(c => c.Name.Contains(searchTerm) ||
                                c.Email.Contains(searchTerm) ||
                                c.Description.Contains(searchTerm))
                    .ToListAsync(),

                // Banners
                Banners = await _context.Banners
                    .Where(b => b.Title.Contains(searchTerm) ||
                                b.BannerName.Contains(searchTerm))
                    .ToListAsync(),

                // Shippings
                Shippings = await _context.Shippings
                    .Where(s => s.City.Contains(searchTerm) ||
                                s.District.Contains(searchTerm) ||
                                s.Ward.Contains(searchTerm) ||
                                s.ShippingMethod.ToString().Contains(searchTerm) ||
                                (isLong && s.ShippingId == searchLong) ||
                                s.Price.ToString().Contains(searchTerm))
                    .ToListAsync(),

                // FooterLinks
                FooterLinks = await _context.FooterLinks
                    .Where(f => f.Title.Contains(searchTerm) ||
                                f.Url.Contains(searchTerm))
                    .ToListAsync(),

                // Articles + ArticleBlocks
                Articles = await _context.Articles
                    .Include(a => a.Blocks)
                    .Where(a => a.Title.Contains(searchTerm) ||
                                a.Intro.Contains(searchTerm) ||
                                a.Blocks.Any(b => b.Paragraph.Contains(searchTerm)))
                    .ToListAsync()
            };

            ViewBag.Keyword = searchTerm;

            return View(model);
        }
    }
}
