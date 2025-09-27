using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{


    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]

    public class OrderController : Controller
    {
        private readonly DataContext _dataContext;
        public OrderController(DataContext dataContext)
        {
            _dataContext = dataContext;
        }

        // Trang chính với phân trang Next/Prev
        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            int totalItems = await _dataContext.Orders.CountAsync();
            int recSkip = (page - 1) * pageSize;

            var data = await _dataContext.Orders
                .Include(o => o.MomoInfos)
                .Include(o => o.VnpayInfos)
                .OrderByDescending(o => o.OrderId)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Pager = new Paginate(totalItems, page, pageSize);
            return View(data);
        }

        // Trang tìm kiếm
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                TempData["warning"] = "Vui lòng nhập từ khóa để tìm kiếm (Mã đơn hàng, Họ tên, Email, SĐT).";
                return RedirectToAction("Index");
            }

            keyword = keyword.Trim();

            var results = await _dataContext.Orders
                .Include(o => o.MomoInfos)
                .Include(o => o.VnpayInfos)
                .Where(o =>
                    o.OrderCode.Contains(keyword) ||
                    o.FullName.Contains(keyword) ||
                    o.UserEmail.Contains(keyword) ||
                    o.Phone.Contains(keyword))
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View(results); // Search.cshtml
        }





        public async Task<IActionResult> ViewOrder(string ordercode)
        {
            var order = await _dataContext.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.MomoInfos)
                 .Include(o => o.VnpayInfos)
                .FirstOrDefaultAsync(o => o.OrderCode == ordercode);

            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }




        [HttpPost]
        [Route("Admin/Order/UpdateOrder")]
        public async Task<IActionResult> UpdateOrder(string ordercode, int status)
        {
            var order = await _dataContext.Orders
                .FirstOrDefaultAsync(o => o.OrderCode == ordercode);

            if (order == null)
            {
                return Json(new { success = false, message = "Đơn hàng không tồn tại." });
            }

            // Nếu đơn đã hủy thì không cho phép cập nhật
            if (order.Status == OrderStatus.Cancelled)
            {
                return Json(new { success = false, message = "Đơn hàng đã bị hủy, không thể thay đổi trạng thái." });
            }

            OrderStatus newStatus = (OrderStatus)status;
            bool isNewlyConfirmed = order.Status != OrderStatus.Confirmed && newStatus == OrderStatus.Confirmed;

            try
            {
                if (isNewlyConfirmed)
                {
                    var orderItems = await _dataContext.OrderItems
                        .Where(oi => oi.OrderCode == ordercode)
                        .ToListAsync();

                    foreach (var item in orderItems)
                    {
                        var product = await _dataContext.Products
                            .FirstOrDefaultAsync(p => p.ProductId == item.ProductId);

                        if (product != null)
                        {
                            if (product.Stock >= item.Quantity)
                            {
                                product.Stock -= item.Quantity;
                                product.Sold += item.Quantity;
                            }
                            else
                            {
                                return Json(new
                                {
                                    success = false,
                                    message = $"Sản phẩm '{product.Name}' không đủ hàng tồn kho."
                                });
                            }
                        }
                    }
                }

                // Cập nhật trạng thái sau khi xử lý tồn kho thành công
                order.Status = newStatus;

                await _dataContext.SaveChangesAsync();

                return Json(new { success = true, message = "Cập nhật đơn hàng thành công." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }


    }
}
