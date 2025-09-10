using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebToYen.Models;
using WebToYen.Repository;

namespace WebToYen.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Manager,Admin")]

    public class UserController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly DataContext _dataContext;


        public UserController(DataContext context,UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _dataContext = context;

        }

        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;

            if (page < 1)
            {
                page = 1;
            }

            // Đếm tổng số dòng trong bảng Category
            int totalItems = await _dataContext.Users.CountAsync();

            // Tính số dòng cần bỏ qua
            int recSkip = (page - 1) * pageSize;

            // Lấy dữ liệu phân trang từ database
            var data = await _dataContext.Users
                .OrderByDescending(c => c.Id)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();

            // Tạo đối tượng phân trang
            var pager = new Paginate(totalItems, page, pageSize);

            // Truyền phân trang qua ViewBag (hoặc ViewModel nếu bạn muốn rõ ràng hơn)
            ViewBag.Pager = pager;

            return View(data);
        }


        [HttpGet]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            var userWithRoles = await _dataContext.Users
    .GroupJoin(_dataContext.UserRoles,
        user => user.Id,
        userRole => userRole.UserId,
        (user, userRoles) => new { user, userRoles })
    .SelectMany(
        temp => temp.userRoles.DefaultIfEmpty(),
        (temp, userRole) => new { temp.user, userRole })
    .GroupJoin(_dataContext.Roles,
        temp => temp.userRole.RoleId,
        role => role.Id,
        (temp, roles) => new { temp.user, RoleName = roles.Select(r => r.Name).FirstOrDefault() })
    .Select(result => new
    {
        User = result.user,
        RoleName = result.RoleName ?? "Chưa phân quyền"
    }).ToListAsync();

        var loggedInUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewBag.LoggedInUserId = loggedInUserId;
            return View(userWithRoles);



        }

        [HttpGet]
        [Route("Create")]
        public async Task<IActionResult> Create()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            return View(new AppUser());

        }

        [HttpGet]
        [Route("Edit")]
        public async Task<IActionResult> Edit(string id)
        {

            if (string.IsNullOrEmpty(id))
            {
                return NotFound();
            }
            var user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound(user);
            }

            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            return View(user);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Edit")]
        public async Task<IActionResult> Edit(string id, AppUser user)
        {
            var existringUser = await _userManager.FindByIdAsync(id);
            if(existringUser == null)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                existringUser.UserName = user.UserName;
                existringUser.Email = user.Email;
                existringUser.PhoneNumber = user.PhoneNumber;
                existringUser.RoleId = user.RoleId;


                var updateUserResult = await _userManager.UpdateAsync(existringUser);
                if (updateUserResult.Succeeded)
                {
                    return RedirectToAction("Index", "User");

                }
                else
                {
                    AddIdentityErrors(updateUserResult);
                    return View(existringUser);
                }
            }
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            TempData["error"] = "Model validation failed";
            var errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList();
            string errorMessage = string.Join("\n", errors);
            return View(existringUser);
        }


        private void AddIdentityErrors(IdentityResult identityResult)
        {
            foreach (var error in identityResult.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("Create")]
        public async Task<IActionResult> Create(AppUser user)
        {
            if (ModelState.IsValid)
            {
                var createUserResult = await _userManager.CreateAsync(user, user.PasswordHash);

                if (createUserResult.Succeeded)
                {
                    var createUser = await _userManager.FindByEmailAsync(user.Email); // Tim user dua vao emali
                    var userId = createUser.Id;
                    var role = _roleManager.FindByIdAsync(user.RoleId);

                    //Gan Quyen
                    var addToRoleResult = await _userManager.AddToRoleAsync(createUser, role.Result.Name);
                    if (!addToRoleResult.Succeeded)
                    {
                        foreach (var error in createUserResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    }
                    return RedirectToAction("Index", "User");

                }
                else
                {
                           
                    
                        foreach (var error in createUserResult.Errors)
                        {
                            ModelState.AddModelError(string.Empty, error.Description);
                        }
                    
                    return View(user);
                }



            }
            else
            {
                TempData["error"] = "Model có một vài thứ bị lỗi";
                List<string> errors = new List<string>();
                foreach(var value in ModelState.Values)
                {
                    foreach(var error in value.Errors)
                    {
                        errors.Add(error.ErrorMessage);
                    }
                    string errorMessage = string.Join("\n", errors);
                    return BadRequest(errorMessage);
                }
            }
            var roles = await _roleManager.Roles.ToListAsync();
            ViewBag.Roles = new SelectList(roles, "Id", "Name");

            return View(user);

        }




        [HttpGet]
        [Route("Delete")]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id)){
                return NotFound();
            }
                var user = await _userManager.FindByIdAsync(id);
            if (user == null) {
            return NotFound();
            }

            var deleteResult = await _userManager.DeleteAsync(user);
            if (deleteResult.Succeeded)
            {
                TempData["success"] = "User đã được xóa.";
                return RedirectToAction("Index");
            }

            TempData["error"] = "Xóa user thất bại.";
            return RedirectToAction("Index");
        }
    }
}
