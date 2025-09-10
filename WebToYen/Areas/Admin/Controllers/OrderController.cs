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

        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;

            if (page < 1)
            {
                page = 1;
            }

            // Đếm tổng số dòng trong bảng Category
            int totalItems = await _dataContext.Orders.CountAsync();

            // Tính số dòng cần bỏ qua
            int recSkip = (page - 1) * pageSize;

            // Lấy dữ liệu phân trang từ database
            var data = await _dataContext.Orders
                .Include(o => o.MomoInfos)
                .Include(o => o.VnpayInfos)
                .OrderByDescending(c => c.OrderId)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();


            // Tạo đối tượng phân trang
            var pager = new Paginate(totalItems, page, pageSize);

            // Truyền phân trang qua ViewBag (hoặc ViewModel nếu bạn muốn rõ ràng hơn)
            ViewBag.Pager = pager;

            return View(data);
        }

        //public async Task<IActionResult> ViewOrder(string ordercode)
        //{


        //    var DetailsOrder = await _dataContext.OrderItems.Include(od => od.Product).Where(od=>od.OrderCode==ordercode).ToListAsync();

        //    return View(DetailsOrder);
        //}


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


        //[HttpPost]
        //[Route("UpdateOrder")]
        //public async Task<IActionResult> UpdateOrder(string ordercode, int status)
        //{
        //    var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == ordercode);
        //    if (order == null)
        //    {
        //        return NotFound();
        //    }
        //    OrderStatus newStatus = (OrderStatus)status;

        //    bool isNewlyConfirmed = order.Status != OrderStatus.Confirmed && newStatus == OrderStatus.Confirmed;

        //    order.Status = newStatus;

        //    try
        //    {
        //        if (isNewlyConfirmed)
        //        {
        //            // Lấy danh sách sản phẩm trong đơn hàng
        //            var orderItems = await _dataContext.OrderItems
        //                .Where(oi => oi.OrderCode == ordercode)
        //                .ToListAsync();

        //            foreach (var item in orderItems)
        //            {
        //                var product = await _dataContext.Products.FirstOrDefaultAsync(p => p.ProductId == item.ProductId);
        //                if (product != null)
        //                {
        //                    // Kiểm tra tồn kho đủ
        //                    if (product.Stock >= item.Quantity)
        //                    {
        //                        product.Stock -= item.Quantity;
        //                        product.Sold += item.Quantity;
        //                    }
        //                    else
        //                    {
        //                        return BadRequest(new
        //                        {
        //                            success = false,
        //                            message = $"Sản phẩm '{product.Name}' không đủ hàng tồn kho."
        //                        });
        //                    }
        //                }
        //            }
        //        }

        //        await _dataContext.SaveChangesAsync();

        //        return Ok(new
        //        {
        //            success = true,
        //            message = "Cập nhật đơn hàng thành công"
        //        });
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, "Cập nhật đơn hàng thất bại: " + ex.Message);
        //    }
        //}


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
