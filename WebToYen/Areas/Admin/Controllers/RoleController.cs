using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        [Route("Admin/Role/Index")]
        public async Task<IActionResult> Index()
        {
            var roles = await _roleManager.Roles.OrderByDescending(r => r.Name).ToListAsync();
            return View(roles);
        }


        [HttpGet]
        [Route("Admin/Role/Search")]
        public async Task<IActionResult> Search(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return RedirectToAction("Index");

            keyword = keyword.Trim();

            var roles = await _roleManager.Roles
                .Where(r => r.Name.Contains(keyword))
                .OrderByDescending(r => r.Name)
                .ToListAsync();

            ViewBag.Keyword = keyword;
            return View("Search", roles);
        }



        [HttpGet]
        [Route("Admin/Role/Create")]
        public IActionResult Create()
        {
            return View();
        }

        [Route("Admin/Role/Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IdentityRole model)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra nếu role đã tồn tại
                var roleExists = await _roleManager.RoleExistsAsync(model.Name);
                if (roleExists)
                {
                    TempData["error"] = "Tên phân quyền đã tồn tại.";
                    return View(model);
                }

                var result = await _roleManager.CreateAsync(new IdentityRole(model.Name));

                if (result.Succeeded)
                {
                    TempData["success"] = "Tạo phân quyền thành công!";
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
            }

            TempData["error"] = "Tạo phân quyền thất bại.";
            return View(model);
        }


        [HttpGet]
        [Route("Admin/Role/Edit")]
        public async Task<IActionResult> Edit(string id)
        {

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            var role = await _roleManager.FindByIdAsync(id);
            return View(role);
        }

        [Route("Admin/Role/Edit")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, IdentityRole model)
        {
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                var role = await _roleManager.FindByIdAsync(id);
                if (role == null)
                {
                    return NotFound();
                }
                role.Name = model.Name;
                try
                {
                    await _roleManager.UpdateAsync(role);
                    TempData["success"] = "Sửa thành công";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Bị lỗi khi cập nhật vai trò");
                }

            }
            return View(model ?? new IdentityRole { Id = id });

        }
        // Đánh dấu phương thức này chỉ chấp nhận HTTP GET request
        [HttpGet]

        // Thiết lập route cho action này là /Delete (ví dụ: /Role/Delete?id=Admin)
        [Route("Admin/Role/Delete")]
        public async Task<IActionResult> Delete(string id)
        {
            // Kiểm tra xem biến id có null hoặc rỗng không
            // Nếu không có id thì trả về lỗi 404 (Không tìm thấy)
            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }

            // Tìm role trong hệ thống thông qua (id chính)
            var role = await _roleManager.FindByIdAsync(id);


            // Nếu không tìm thấy role thì trả về lỗi 404
            if (role == null)
            {
                return NotFound();
            }

            try
            {
                // Thực hiện xóa role khỏi hệ thống
                await _roleManager.DeleteAsync(role);

                // Lưu thông báo thành công vào TempData để hiển thị sau khi chuyển trang
                TempData["success"] = "Xóa Thành Công";
            }
            catch (Exception ex)
            {
                // Nếu có lỗi khi xóa, thêm lỗi vào ModelState (để hiển thị ở View nếu cần)
                ModelState.AddModelError("", "Lỗi");
            }

            // Chuyển hướng người dùng về trang Index (danh sách các role)
            return RedirectToAction("Index", "Role", new { area = "Admin" });

        }

    }
}
