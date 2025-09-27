using Microsoft.AspNetCore.Mvc;

namespace WebToYen.Controllers
{
    public class TermsOfServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
