using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Controllers
{
    public class CartController : Controller
    {
        private readonly DataContext _dataContext;
        public CartController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }





        public IActionResult Index()
        {
            List<CartItem> cartItems = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();

            decimal shippingPrice = 0;
            bool hasShippingInfo = HttpContext.Session.GetString("HasShippingInfo") == "true";

            if (hasShippingInfo)
            {
                var shippingPriceCookie = Request.Cookies["ShippingPrice"];
                if (!string.IsNullOrEmpty(shippingPriceCookie))
                {
                    shippingPrice = JsonConvert.DeserializeObject<decimal>(shippingPriceCookie);
                }
            }

            ViewBag.HasShippingInfo = hasShippingInfo; // ✅ Thêm dòng này để truyền sang view

            if (!cartItems.Any())
            {
                ViewBag.CartEmpty = true;
                return View(new Cart
                {
                    CartItems = new List<CartItem>(),
                    GrandlTotal = 0,
                    ShippingCost = shippingPrice
                });
            }

            Cart cart = new()
            {
                CartItems = cartItems,
                GrandlTotal = cartItems.Sum(item => item.TotalPrice),
                ShippingCost = shippingPrice
            };

            return View(cart);
        }



        public IActionResult Add(int id)
        {
            // Lấy sản phẩm theo id
            var product = _dataContext.Products
                .Include(p => p.ProductImages) // load ảnh
                .FirstOrDefault(p => p.ProductId == id); ;

            if (product == null)
                return NotFound();

            // Lấy giỏ hàng từ Session
            var cart = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
            if (cartItem == null)
                cart.Add(new CartItem(product));
            else
                cartItem.Quantity++;

            // Lưu lại vào session
            HttpContext.Session.SetJson("CartItems", cart);

            // Báo thành công qua TempData
            TempData["success"] = "Đã thêm sản phẩm vào giỏ hàng!";

            return Redirect(Request.Headers["Referer"].ToString());
        }





        public async Task<IActionResult> Decrease(int Id)
        {
            List<CartItem> cart = HttpContext.Session.GetJson<List<CartItem>>("CartItems");
            CartItem cartItem = cart.Where(c => c.ProductId == Id).FirstOrDefault();
            if(cartItem.Quantity > 1)
            {
                --cartItem.Quantity;
            }
            else
            {
                cart.RemoveAll(p => p.ProductId == Id);
            }
            if(cart.Count == 0)
            {
                HttpContext.Session.Remove("CartItems");

            }
            else
            {
                HttpContext.Session.SetJson("CartItems",cart);

            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Increase(int Id)
        {
            Product product = await _dataContext.Products.Where(p => p.ProductId == Id).FirstOrDefaultAsync();

            List<CartItem> cart = HttpContext.Session.GetJson<List<CartItem>>("CartItems");
            CartItem cartItem = cart.Where(c => c.ProductId == Id).FirstOrDefault();
            if (cartItem.Quantity >= 1 && product.Stock > cartItem.Quantity)
            {
                ++cartItem.Quantity;
                TempData["success"] = "Thêm sản phẩm thành công";
            }
            else
            {
                //cart.RemoveAll(p => p.ProductId == Id);
                TempData["success"] = "Số lượng sản phẩm đã đạt tối đa trong kho";
            }
            if (cart.Count == 0)
            {
                HttpContext.Session.Remove("CartItems");

            }
            else
            {
                HttpContext.Session.SetJson("CartItems", cart);

            }

            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Remove(int Id)
        {
            List<CartItem> cart = HttpContext.Session.GetJson<List<CartItem>>("CartItems");

            cart.RemoveAll(p => p.ProductId == Id);
            if(cart.Count == 0)
            {
                HttpContext.Session.Remove("CartItems");
            }
            else
            {
                HttpContext.Session.SetJson("CartItems", cart);

            }

            return RedirectToAction("Index");

        }

        public async Task<IActionResult> Clear() 
        {
            HttpContext.Session.Remove("CartItems");
            return RedirectToAction("Index");

        }

        // Tinh Phi Ship
        [HttpPost]
        [Route("Cart/GetShipping")]
        public async Task<IActionResult> GetShipping(Shipping shipping, string tinh,string quan,string phuong)
        {

            var existingShipping = await _dataContext.Shippings
                .FirstOrDefaultAsync(x => x.City == tinh && x.District == quan && x.Ward == phuong);
            decimal shippingPrice = 0;
            if (existingShipping != null)
            {

                shippingPrice = existingShipping.Price;
            }
            else
            {
                shippingPrice = 50000;
            }
            var shippingPriceJson = JsonConvert.SerializeObject(shippingPrice);
            try
            {
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Expires = DateTimeOffset.UtcNow.AddMinutes(30),
                    Secure = true
                };
                Response.Cookies.Append("ShippingPrice", shippingPriceJson, cookieOptions);
                HttpContext.Session.SetString("HasShippingInfo", "true");


            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding shipping price cookie:{ex.Message}");
            }
            return Json(new { shippingPrice });



           
        }



        public IActionResult BuyNow(int id)
        {
            // Lấy sản phẩm theo id
            var product = _dataContext.Products
                .Include(p => p.ProductImages) // load ảnh
                .FirstOrDefault(p => p.ProductId == id);

            if (product == null)
                return NotFound();

            // Lấy giỏ hàng từ Session
            var cart = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();

            var cartItem = cart.FirstOrDefault(c => c.ProductId == id);
            if (cartItem == null)
                cart.Add(new CartItem(product));
            else
                cartItem.Quantity++;

            // Lưu lại vào session
            HttpContext.Session.SetJson("CartItems", cart);

            // 👉 Không cần TempData vì không show modal
            return RedirectToAction("Index", "Payment");
        }



        [HttpPost]
        [Route("Cart/ApplyCoupon")]
        public IActionResult ApplyCoupon(string code)
        {
            // ✅ BƯỚC 1: Kiểm tra đã nhập địa chỉ chưa
            bool hasShippingInfo = HttpContext.Session.GetString("HasShippingInfo") == "true";
            if (!hasShippingInfo)
            {
                return Json(new
                {
                    success = false,
                    message = "Vui lòng nhập địa chỉ giao hàng trước khi sử dụng mã giảm giá."
                });
            }

            // BƯỚC 2: Kiểm tra mã rỗng
            if (string.IsNullOrEmpty(code))
                return Json(new { success = false, message = "Chưa nhập mã giảm giá" });

            // BƯỚC 3: Tìm mã trong database
            var promotion = _dataContext.Promotions
                .FirstOrDefault(p => p.Code == code && p.IsActive
                                     && p.StartDate <= DateTime.Now
                                     && p.EndDate >= DateTime.Now);

            if (promotion == null)
                return Json(new { success = false, message = "Mã giảm giá không hợp lệ hoặc đã hết hạn" });

            var cartItems = HttpContext.Session.GetJson<List<CartItem>>("CartItems") ?? new List<CartItem>();
            if (!cartItems.Any())
                return Json(new { success = false, message = "Giỏ hàng trống" });

            // Tính giảm giá
            decimal grandTotal = cartItems.Sum(c => c.TotalPrice);
            decimal discountAmount = (promotion.DiscountType == DiscountType.Percent)
                ? grandTotal * promotion.DiscountValue / 100
                : promotion.DiscountValue;

            // Lưu vào Session
            HttpContext.Session.SetString("CouponCode", promotion.Code);
            HttpContext.Session.SetString("DiscountAmount", discountAmount.ToString());

            // Tính lại tổng tiền
            decimal shippingCost = 0;
            var shippingCookie = Request.Cookies["ShippingPrice"];
            if (!string.IsNullOrEmpty(shippingCookie))
            {
                shippingCost = JsonConvert.DeserializeObject<decimal>(shippingCookie);
            }

            decimal newTotal = grandTotal - discountAmount + shippingCost;
            if (newTotal < 0) newTotal = 0;

            return Json(new
            {
                success = true,
                discountText = promotion.DiscountType == DiscountType.Percent
                                ? promotion.DiscountValue + "%"
                                : promotion.DiscountValue.ToString("N0") + " đ",
                discountAmount = discountAmount,
                grandTotal = grandTotal,
                shippingCost = shippingCost,
                hasShipping = true,
                newTotal = newTotal
            });
        }




    }
}
