using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]

    public class ShippingController : Controller
    {


        private readonly DataContext _dataContext;


        public ShippingController(DataContext context)
        {

            _dataContext = context;

        }


        public async Task<IActionResult> Index()
        {
            var shippingList = await _dataContext.Shippings.ToArrayAsync();
            ViewBag.Shippings = shippingList;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> StoreShipping(string tinh, string quan, string phuong, decimal price)
        {
            try
            {
                // Kiểm tra trùng
                var exists = await _dataContext.Shippings.AnyAsync(s =>
                    s.City == tinh &&
                    s.District == quan &&
                    s.Ward == phuong);

                if (exists)
                {
                    return Ok(new { duplicate = true, message= "Dữ liệu trùng lặp." });
                }

                // Tạo mới
                var shipping = new Shipping
                {
                    City = tinh,
                    District = quan,
                    Ward = phuong,
                    Price = price,
                    Country = "Vietnam",
                    IsActive = true,
                };

                await _dataContext.Shippings.AddAsync(shipping);
                await _dataContext.SaveChangesAsync();

                return Ok(new { success = true, message = "Thêm phí vận chuyển thành công." });
            }
            catch (Exception)
            {
                return StatusCode(500, "Lỗi.");
            }
        }



        public async Task<IActionResult> Delete(int Id)
        {
            Shipping shipping = await _dataContext.Shippings.FindAsync(Id);
            _dataContext.Shippings.Remove(shipping);
            await _dataContext.SaveChangesAsync();
            TempData["success"] = "Đã được xóa thành công";
            return RedirectToAction("Index");

        }



    }
}
