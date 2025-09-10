using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System.Security.Claims;
using WebToYen.Areas.Admin.Repository;
using WebToYen.Models;
using WebToYen.Models.Momo;
using WebToYen.Models.Vnpay;
using WebToYen.Repository;
using WebToYen.Services.Momo;
using WebToYen.Services.Vnpay;

namespace WebToYen.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly IVnPayService _vnPayService;
        private readonly IMomoService _momoService;
        private readonly DataContext _datacontext;
        private readonly IEmailSender _emailSender;

        public CheckoutController(DataContext context, IEmailSender emailSender, IVnPayService vnPayService, IMomoService momoService)
        {
            _datacontext = context;
            _emailSender = emailSender;
            _vnPayService = vnPayService;
            _momoService = momoService;
        }



        // Nhập địa chỉ
        [HttpGet]
        public IActionResult Checkout() => View();

        // Tạo OrderDraft từ giỏ hàng
        [HttpPost]
        public IActionResult Checkout(OrderDraft draftData)
        {
            var cartItems = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new();
            if (!cartItems.Any())
            {
                TempData["error"] = "Giỏ hàng trống!";
                return RedirectToAction("Index", "Cart");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            if (string.IsNullOrEmpty(userEmail))
            {
                TempData["error"] = "Bạn cần đăng nhập để đặt hàng!";
                return RedirectToAction("Login", "Account");
            }

            // Tính phí ship + giảm giá
            decimal shippingFee = Request.Cookies["ShippingPrice"] != null
                ? decimal.Parse(Request.Cookies["ShippingPrice"])
                : 0;
            decimal discountAmount = HttpContext.Session.GetString("DiscountAmount") != null
                ? decimal.Parse(HttpContext.Session.GetString("DiscountAmount"))
                : 0;

            var draft = new OrderDraft
            {
                UserId = userId,
                UserEmail = userEmail,
                FullName = draftData.FullName,
                Phone = draftData.Phone,
                City = draftData.City,
                District = draftData.District,
                Ward = draftData.Ward,
                StreetAddress = draftData.StreetAddress,
                ShippingAddress = $"{draftData.StreetAddress}, {draftData.Ward}, {draftData.District}, {draftData.City}",
                ShippingFee = shippingFee,
                CouponCode = HttpContext.Session.GetString("CouponCode"),
                DiscountAmount = discountAmount,
                TotalAmount = cartItems.Sum(c => c.TotalPrice) - discountAmount + shippingFee,
                Status = "Pending",
                CreatedAt = DateTime.Now,
                OrderDraftItems = cartItems.Select(c => new OrderDraftItem
                {
                    ProductId = c.ProductId,
                    Quantity = c.Quantity,
                    UnitPrice = c.UnitPrice
                }).ToList()
            };

            _datacontext.OrderDrafts.Add(draft);
            _datacontext.SaveChanges();

            HttpContext.Session.SetInt32("OrderDraftId", draft.OrderDraftId);

            return RedirectToAction("PaymentMethod");
        }


        public IActionResult Payment(int orderId)
        {
            var order = _datacontext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(o => o.OrderId == orderId);

            if (order == null)
            {
                return NotFound(); // hoặc redirect ra trang lỗi
            }

            return View(order); // sẽ gọi tới Views/Checkout/Payment.cshtml
        }


        // Chọn phương thức thanh toán
        public IActionResult PaymentMethod()
        {
            var draftId = HttpContext.Session.GetInt32("OrderDraftId");
            var draft = _datacontext.OrderDrafts
                .Include(d => d.OrderDraftItems)
                .ThenInclude(i => i.Product)
                .FirstOrDefault(d => d.OrderDraftId == draftId);

            if (draft == null)
            {
                TempData["error"] = "Không tìm thấy đơn hàng!";
                return RedirectToAction("Index", "Cart");
            }

            // Convert OrderDraft → Order để view nhận đúng model
            var order = new Order
            {
                UserId = draft.UserId,
                UserEmail = draft.UserEmail,
                FullName = draft.FullName,
                Phone = draft.Phone,
                City = draft.City,
                District = draft.District,
                Ward = draft.Ward,
                StreetAddress = draft.StreetAddress,
                ShippingAddress = draft.ShippingAddress,
                ShippingFee = draft.ShippingFee,
                CouponCode = draft.CouponCode,
                DiscountAmount = draft.DiscountAmount,
                TotalAmount = draft.TotalAmount,
                OrderCode = draft.OrderCode ?? Guid.NewGuid().ToString(),
                Status = OrderStatus.Pending,
                PaymentMethod = draft.PaymentMethod,
                OrderItems = draft.OrderDraftItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    Product = i.Product,
                    OrderCode = draft.OrderCode
                }).ToList()
            };

            return View(order);
        }


        // Xác nhận phương thức
        [HttpPost]
        public async Task<IActionResult> ConfirmPayment(string paymentMethod)
        {
            var draftId = HttpContext.Session.GetInt32("OrderDraftId");
            var draft = _datacontext.OrderDrafts
                .Include(d => d.OrderDraftItems)
                .FirstOrDefault(d => d.OrderDraftId == draftId);

            if (draft == null || draft.Status != "Pending")
            {
                TempData["error"] = "Phiên đặt hàng hết hạn hoặc đã thanh toán!";
                return RedirectToAction("Index", "Cart");
            }

            draft.PaymentMethod = paymentMethod;
            _datacontext.SaveChanges();

            if (paymentMethod == "COD")
            {
                return RedirectToAction("ConfirmCod");
            }
            else if (paymentMethod == "VNPAY")
            {
                // Luôn tạo mã giao dịch VNPay mới
                var txnRef = Guid.NewGuid().ToString("N").Substring(0, 20);
                draft.PaymentMethod = "VNPAY";
                draft.OrderCode = txnRef; // lưu lại trong draft luôn
                _datacontext.SaveChanges();

                var paymentInfo = new PaymentInformationModel
                {
                    OrderId = txnRef,
                    OrderType = "billpayment",
                    Amount = (long)(draft.TotalAmount * 100),
                    OrderDescription = $"Thanh toán đơn nháp {txnRef}",
                    Name = draft.FullName,
                    ReturnUrl = $"{Request.Scheme}://{Request.Host}/Checkout/PaymentCallbackVnpay",
                    IpnUrl = $"{Request.Scheme}://{Request.Host}/Checkout/VnpayIpn"
                };

                return Redirect(_vnPayService.CreatePaymentUrl(paymentInfo, HttpContext));
            }
            else if (paymentMethod == "MOMO")
            {
                var momoRequest = new MomoOrderInfo
                {
                    OrderId = Guid.NewGuid().ToString("N"),
                    Amount = (long)draft.TotalAmount,
                    OrderInfo = $"Thanh toán đơn hàng {draft.OrderDraftId}",
                    ReturnUrl = $"{Request.Scheme}://{Request.Host}/Checkout/PaymentCallbackMomo",
                    NotifyUrl = $"{Request.Scheme}://{Request.Host}/Checkout/MomoIpn",
                    FullName = draft.FullName
                };

                var momoResponse = await _momoService.CreatePaymentAsync(momoRequest);

                if (momoResponse.ResultCode == 0)
                {
                    return Redirect(momoResponse.PayUrl); // ✅ Redirect sang MoMo
                }

                TempData["error"] = $"MoMo lỗi: {momoResponse.Message}";
                return RedirectToAction("PaymentFailed");
            }


            return RedirectToAction("PaymentFailed");
        }

        [HttpGet]
        public async Task<IActionResult> PaymentCallBackMomo()
        {
            var requestQuery = HttpContext.Request.Query;
            var response = await _momoService.PaymentExecuteAsync(requestQuery);
            string resultCode = requestQuery["resultCode"];
            string message = requestQuery["message"];

            var draftId = HttpContext.Session.GetInt32("OrderDraftId");
            var draft = _datacontext.OrderDrafts
                .Include(d => d.OrderDraftItems)
                .FirstOrDefault(d => d.OrderDraftId == draftId);

            if (draft == null)
            {
                TempData["error"] = "Phiên đặt hàng đã hết hạn hoặc không tồn tại!";
                return RedirectToAction("Index", "Cart");
            }

            if (resultCode == "0") // ✅ Thành công
            {
                string orderCode = Guid.NewGuid().ToString("N");

                // Convert draft → Order
                var order = ConvertDraftToOrder(draft, "MoMo", "Paid", orderCode);
                _datacontext.Orders.Add(order);
                await _datacontext.SaveChangesAsync();

                // Lưu MoMo transaction
                var momoInfo = new MomoInfo
                {
                    FullName = draft.FullName,
                    OrderRefId = order.OrderId,
                    MomoOrderId = requestQuery["orderId"],
                    Amount = decimal.Parse(requestQuery["amount"]),
                    OrderInfo = requestQuery["orderInfo"],
                    TransId = requestQuery["transId"],
                    DatePaid = DateTime.Now
                };
                _datacontext.MomoInfos.Add(momoInfo);

                // Gửi email xác nhận
                var subject = "Đặt hàng thành công (MoMo)";
                var messageEmail = $"Xin chào {order.FullName}, đơn hàng {order.OrderCode} đã được thanh toán thành công qua MoMo.";
                await _emailSender.SendEmailAsync(order.UserEmail, subject, messageEmail);

                // Xoá draft và session
                _datacontext.OrderDrafts.Remove(draft);
                await _datacontext.SaveChangesAsync();
                HttpContext.Session.Remove("OrderDraftId");
                HttpContext.Session.Remove("CartItems");

                return RedirectToAction("Payment", new { orderId = order.OrderId });
            }
            else
            {
                draft.Status = "Failed";
                _datacontext.SaveChanges();
                TempData["error"] = $"Thanh toán MoMo thất bại: {message}";
                return RedirectToAction("PaymentFailed");
            }
        }




        // COD → convert ngay thành Order
        public IActionResult ConfirmCod()
        {
            var draftId = HttpContext.Session.GetInt32("OrderDraftId");
            var draft = _datacontext.OrderDrafts
                .Include(d => d.OrderDraftItems)
                .FirstOrDefault(d => d.OrderDraftId == draftId);

            if (draft == null) return RedirectToAction("Cart", "Index");

            var order = ConvertDraftToOrder(draft, "COD", "Paid");
            _datacontext.Orders.Add(order);
            _datacontext.SaveChanges();

            HttpContext.Session.Remove("OrderDraftId");
            HttpContext.Session.Remove("CartItems");

            return RedirectToAction("Payment", new { orderId = order.OrderId });
        }

        // VNPay callback
        [HttpGet]
        public async Task<IActionResult> PaymentCallbackVnpay()
        {
            var response = _vnPayService.PaymentExecute(Request.Query);
            var draftId = HttpContext.Session.GetInt32("OrderDraftId");
            var draft = _datacontext.OrderDrafts
                .Include(d => d.OrderDraftItems)
                .FirstOrDefault(d => d.OrderDraftId == draftId);

            if (draft == null) return RedirectToAction("Index", "Cart");

            string txnRef = Request.Query["vnp_TxnRef"];

            if (response.Success && response.VnPayResponseCode == "00") // ✅ Thành công
            {
                var order = ConvertDraftToOrder(draft, "VNPAY", "Paid", txnRef);
                _datacontext.Orders.Add(order);
                await _datacontext.SaveChangesAsync(); // lưu order trước để có OrderId

                // ✅ Lưu thông tin giao dịch VNPay
                var vnpayInfo = new VnpayInfo
                {
                    OrderId = order.OrderId,
                    TransactionId = Request.Query["vnp_TransactionNo"],
                    PaymentId = txnRef,
                    BankCode = Request.Query["vnp_BankCode"],
                    Amount = Convert.ToDecimal(Request.Query["vnp_Amount"]) / 100, // VNPay trả về *100
                    VnPayResponseCode = response.VnPayResponseCode,
                    DatePaid = DateTime.Now
                };
                _datacontext.VnpayInfos.Add(vnpayInfo);

                // Gửi email xác nhận
                var subject = "Đặt hàng thành công (VNPay)";
                var messageEmail = $"Xin chào {order.FullName}, đơn hàng {order.OrderCode} đã được thanh toán thành công qua VNPay.";
                await _emailSender.SendEmailAsync(order.UserEmail, subject, messageEmail);

                // Xoá draft và session
                _datacontext.OrderDrafts.Remove(draft);
                await _datacontext.SaveChangesAsync();

                HttpContext.Session.Remove("OrderDraftId");
                HttpContext.Session.Remove("CartItems");

                return RedirectToAction("Payment", new { orderId = order.OrderId });
            }

            else
            {
                draft.Status = "Failed";
                _datacontext.SaveChanges();
                TempData["error"] = "Thanh toán VNPay thất bại!";
                return RedirectToAction("PaymentFailed");
            }
        }


        // Convert Draft → Order
        private Order ConvertDraftToOrder(OrderDraft draft, string method, string status, string txnRef = null)
        {
            OrderStatus orderStatus = Enum.TryParse<OrderStatus>(status, out var s) ? s : OrderStatus.Pending;
            string orderCode = txnRef ?? Guid.NewGuid().ToString();

            return new Order
            {
                UserId = draft.UserId,
                UserEmail = draft.UserEmail,
                FullName = draft.FullName,
                Phone = draft.Phone,
                City = draft.City,
                District = draft.District,
                Ward = draft.Ward,
                StreetAddress = draft.StreetAddress,
                ShippingAddress = draft.ShippingAddress,
                ShippingFee = draft.ShippingFee,
                CouponCode = draft.CouponCode,
                DiscountAmount = draft.DiscountAmount,
                TotalAmount = draft.TotalAmount,
                OrderCode = orderCode,
                Status = orderStatus,
                OrderDate = DateTime.Now,
                PaymentMethod = method,
                OrderItems = draft.OrderDraftItems.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    OrderCode = orderCode
                }).ToList()
            };
        }

    }
}
