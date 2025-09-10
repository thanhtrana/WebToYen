using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using WebToYen.Models;
using WebToYen.Models.Momo;
using WebToYen.Models.Vnpay;
using WebToYen.Repository;
using WebToYen.Services.Momo;
using WebToYen.Services.Vnpay;

namespace WebToYen.Controllers
{
    public class PaymentController : Controller
    {
        private readonly DataContext _dataContext;
        private IMomoService _momoService;
        private readonly IVnPayService _vnPayService;


        public PaymentController(DataContext dataContext, IMomoService momoService, IVnPayService vnPayService)
        {
            _dataContext = dataContext;
            _momoService = momoService;
            _vnPayService = vnPayService;
        }

        public IActionResult Index()
        {
            // Lấy cart từ session
            var cartItems = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();

            if (!cartItems.Any())
            {
                TempData["error"] = "Giỏ hàng của bạn đang trống, vui lòng chọn sản phẩm trước khi thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var cart = new Cart
            {
                CartItems = cartItems,
                GrandlTotal = cartItems.Sum(i => i.TotalPrice)
            };

            return View(cart);
        }



        [HttpPost]
        [Route("CreatePaymentMomo")]
        public async Task<IActionResult> CreatePaymentMomo(MomoOrderInfo model)
        {
            if (model == null)
            {
                TempData["error"] = "Lỗi: không nhận được dữ liệu thanh toán.";
                return RedirectToAction("Index", "Cart");
            }

            var cartItems = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();
            if (!cartItems.Any())
            {
                TempData["error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            // Shipping & Discount
            decimal shippingFee = 0;
            var shippingPriceCookie = Request.Cookies["ShippingPrice"];
            if (!string.IsNullOrEmpty(shippingPriceCookie))
                shippingFee = JsonConvert.DeserializeObject<decimal>(shippingPriceCookie);

            decimal discountAmount = 0;
            var discountStr = HttpContext.Session.GetString("DiscountAmount");
            if (!string.IsNullOrEmpty(discountStr))
                discountAmount = decimal.Parse(discountStr);

            decimal totalAmount = cartItems.Sum(i => i.TotalPrice) - discountAmount + shippingFee;
            model.Amount = (long)totalAmount;

            var response = await _momoService.CreatePaymentAsync(model);
            if (response == null || string.IsNullOrEmpty(response.PayUrl))
            {
                TempData["error"] = "Không thể tạo thanh toán MoMo. Vui lòng thử lại sau.";
                return RedirectToAction("Index", "Cart");
            }

            return Redirect(response.PayUrl);
        }

        [HttpPost]
        public IActionResult CreatePaymentUrlVnpay(PaymentInformationModel model)
        {
            var url = _vnPayService.CreatePaymentUrl(model, HttpContext);

            return Redirect(url);
        }


        //[HttpGet]
        //public IActionResult PaymentCallBack()
        //{
        //    var response = _momoService.PaymentExecuteAsync(HttpContext.Request.Query);

        //    // ⚠️ Ở đây bạn cần kiểm tra resultCode (MoMo sẽ trả về 0 nếu thành công)
        //    if (HttpContext.Request.Query["resultCode"] == "0")
        //    {
        //        // ✅ update trạng thái đơn hàng = "Đã thanh toán"
        //        TempData["success"] = "Thanh toán MoMo thành công!";
        //    }
        //    else
        //    {
        //        string message = HttpContext.Request.Query["message"];
        //        TempData["error"] = $"Thanh toán thất bại hoặc bị hủy. Lý do: {message}";
        //        return RedirectToAction("Index", "Cart"); // 🔄 quay về giỏ hàng
        //    }

        //    return View(response); // View hiển thị kết quả thanh toán
        //}




    }
}
