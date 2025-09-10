using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]
    public class DashboardController : Controller
    {

        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _environment;

        public DashboardController(DataContext context, IWebHostEnvironment environment)
        {
            _dataContext = context;
            _environment = environment;
        }


        public IActionResult Index()
        {
            var count_product = _dataContext.Products.Count();
            var count_order = _dataContext.Orders.Count();
            var count_category = _dataContext.Categories.Count();
            var count_user = _dataContext.Users.Count();

            ViewBag.CountProduct = count_product;
            ViewBag.CountOrder = count_order;
            ViewBag.CountCategory = count_category;
            ViewBag.CountUser = count_user;


            return View();
        }


        [HttpPost]
        public async Task<IActionResult> GetChartData()
        {
            var data = _dataContext.Statistical.Select(s => new
            {
                date = s.DateCreate.ToString("yyyy-MM-dd"),
                sold = s.TotalProductsSold,
                quantity = s.TotalQuantity,
                revenue = s.TotalRevenue,
                profit = s.TotalProfit,
            })
            .ToList();


            return Json(data);
        }


    }

}
