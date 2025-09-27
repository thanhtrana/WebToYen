using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;
using WebToYen.Services;

namespace WebToYen.Controllers
{
    public class SubscriberController : Controller
    {

        private readonly DataContext _dataContext;
        private readonly EmailService _emailService;

        public SubscriberController(DataContext context, EmailService emailService)
        {
            _dataContext = context;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Error"] = "Vui lòng nhập email.";
                return Redirect(Request.Headers["Referer"].ToString());
            }

            var subscriber = new Subscriber { Email = email };
            _dataContext.Subscribers.Add(subscriber);
            await _dataContext.SaveChangesAsync();

            // Gửi email cảm ơn
            string subject = "Cảm ơn bạn đã đăng ký nhận tin từ CiCi Thượng Đỉnh Yến";
            string body = $@"
            <h3>Xin chào,</h3>
            <p>Cảm ơn bạn đã đăng ký nhận bản tin của <b>CiCi Thượng Đỉnh Yến</b>.</p>
            <p>Chúng tôi sẽ gửi tới bạn những thông tin ưu đãi và sản phẩm mới nhất.</p>
            <br/>
            <p>Trân trọng,</p>
            <p><b>CiCi Thượng Đỉnh Yến</b></p>";

            await _emailService.SendEmailAsync(email, subject, body);

            TempData["Success"] = "Đăng ký email thành công! Vui lòng kiểm tra hộp thư của bạn.";
            return Redirect(Request.Headers["Referer"].ToString());
        }




        // Admin: xem danh sách email
        public IActionResult Index()
        {
            var subscribers = _dataContext.Subscribers.ToList();
            return View(subscribers);
        }



    }
}
