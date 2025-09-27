using Microsoft.AspNetCore.Mvc;

namespace WebToYen.Controllers
{
    public class PolicyController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        // GET: /Policy/Return
        public IActionResult Return()
        {
            return View(); // sẽ tìm View tên Return.cshtml
        }
        public IActionResult PrivacyPolicy()
        {
            return View(); // sẽ tìm View tên Return.cshtml
        }
        public IActionResult Shipping()
        {
            return View();
        }
        public IActionResult Payment()
        {
            return View();
        }

    }
}
