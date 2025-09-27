using Microsoft.AspNetCore.Mvc;

namespace WebToYen.Controllers
{
    public class NewsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
