using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebToYen.Migrations;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Controllers
{
    public class HomeController : Controller
    {
        private readonly DataContext _datacontext;
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger, DataContext context)
        {
            _logger = logger;
            _datacontext = context;
        }

        public IActionResult Index()
        {
            var products = _datacontext.Products
                .Include(p => p.ProductImages)
                .ToList();

            var banners = _datacontext.Banners
                .Where(s => s.Status==1)
                .ToList();
            ViewBag.Banners = banners;

            return View(products);
        }


        //public IActionResult SalePartialProducts()
        //{
        //    var saleProducts = _datacontext.Products
        //  .Where(p => p.DiscountPrice != null && p.DiscountPrice < p.Price)
        //  .Include(p => p.ProductImages)
        //  .ToList();

        //    return View(saleProducts);
        //}


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int statuscode)
        {
            if (statuscode == 404)
            {
                return View("NotFound");
            }
            else
            {

            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
            }
        }


        //public IActionResult Contact()
        //{


        //    return View();
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Contact(Contact model)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        TempData["error"] = "Vui lòng nhập đầy đủ và chính xác thông tin.";
        //        return View(model); // Hiển thị lại view với dữ liệu nhập
        //    }

        //    model.CreatedAt = DateTime.Now;
        //    model.ContactType = "Khách hàng liên hệ từ website"; // hoặc có thể để null
        //    _datacontext.Contacts.Add(model);
        //    await _datacontext.SaveChangesAsync();

        //    TempData["success"] = "Cảm ơn bạn đã gửi liên hệ. Chúng tôi sẽ phản hồi sớm nhất!";

        //    return RedirectToAction(nameof(Contact));
        //}


        public async Task<IActionResult> Contact()
        {
            // Lấy công ty và 2 cửa hàng đầu tiên
            var company = await _datacontext.CompanyInfos
                                            .Include(c => c.Stores)
                                            .FirstOrDefaultAsync();

            if (company != null)
                company.Stores = company.Stores.Take(2).ToList();

            // Truyền company vào ViewBag cho partial view
            ViewBag.Company = company;

            // Tạo model Contact trống để form hoạt động
            var contact = new Contact();

            return View(contact); // view chính dùng model Contact
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(Contact model)
        {
            if (!ModelState.IsValid)
            {
                TempData["error"] = "Vui lòng nhập đầy đủ và chính xác thông tin.";

                // load lại company để partial view không null
                var company = await _datacontext.CompanyInfos
                                                .Include(c => c.Stores)
                                                .FirstOrDefaultAsync();
                if (company != null)
                    company.Stores = company.Stores.Take(2).ToList();
                ViewBag.Company = company;

                return View(model);
            }

            model.CreatedAt = DateTime.Now;
            model.ContactType = "Khách hàng liên hệ từ website";
            _datacontext.Contacts.Add(model);
            await _datacontext.SaveChangesAsync();

            TempData["success"] = "Cảm ơn bạn đã gửi liên hệ!";
            return RedirectToAction(nameof(Contact));
        }



        [HttpGet]
        public IActionResult AboutUs()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SubmitConsult(ContactFormModel model)
        {
            if (ModelState.IsValid)
            {
                var contact = new Contact
                {
                    Name = model.Name,
                    Email = model.Email,
                    Phone = model.Phone,
                    Description = "Dịch vụ: " + model.Service,
                    ContactType = "Form tư vấn",
                    CreatedAt = DateTime.Now
                };

                _datacontext.Contacts.Add(contact);
                _datacontext.SaveChanges();

                TempData["Message"] = "Cảm ơn bạn đã gửi thông tin!";
                return RedirectToAction("AboutUs");
            }

            return View("AboutUs", model);
        }






    }
}
