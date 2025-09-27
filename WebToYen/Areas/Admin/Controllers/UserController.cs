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

        // GET: /Admin/User
        [HttpGet]
        public async Task<IActionResult> Index(int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            int totalItems = await _dataContext.Users.CountAsync();
            int recSkip = (page - 1) * pageSize;

            var users = await _dataContext.Users
                .OrderByDescending(u => u.Id)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Pager = new Paginate(totalItems, page, pageSize);
            ViewBag.Keyword = ""; // để giữ giá trị search khi vào Index
            return View(users);
        }

        // GET: /Admin/User/Search
        [HttpGet]
        public async Task<IActionResult> Search(string keyword, int page = 1)
        {
            const int pageSize = 10;
            if (page < 1) page = 1;

            if (string.IsNullOrWhiteSpace(keyword))
                return RedirectToAction("Index");

            keyword = keyword.Trim();

            var query = _dataContext.Users
                .Where(u => u.UserName.Contains(keyword)
                         || u.Email.Contains(keyword)
                         || u.PhoneNumber.Contains(keyword));

            int totalItems = await query.CountAsync();
            int recSkip = (page - 1) * pageSize;

            var users = await query
                .OrderByDescending(u => u.Id)
                .Skip(recSkip)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Pager = new Paginate(totalItems, page, pageSize);
            ViewBag.Keyword = keyword; // giữ lại từ khóa trong input
            return View("Index", users); // dùng lại view Index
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
