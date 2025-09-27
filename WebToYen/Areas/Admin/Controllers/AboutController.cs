using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
        [Area("Admin")]
        [Authorize(Roles = "Manager,Admin")]
        [Route("Admin/[controller]/[action]")]

    public class AboutController : Controller
    {

        private readonly DataContext _dataContext;
        private readonly IWebHostEnvironment _environment;


        public AboutController(DataContext context, IWebHostEnvironment environment)
        {
            _dataContext = context;
            _environment = environment;



        }
        public IActionResult Index()
        {
            return View();
        }


        // Hiển thị danh sách yêu cầu tư vấn
        public IActionResult ContactForms()
        {
            var list = _dataContext.ContactForms
                               .OrderByDescending(c => c.CreatedAt)
                               .ToList();
            return View(list);
        }

        // Nếu muốn xem chi tiết từng form
        public IActionResult ContactFormDetail(int id)
        {
            var form = _dataContext.ContactForms.FirstOrDefault(c => c.Id == id);
            if (form == null) return NotFound();
            return View(form);
        }
    }
}
