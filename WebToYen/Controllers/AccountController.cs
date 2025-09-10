using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using WebToYen.Models;
using WebToYen.Models.ViewModel;
using WebToYen.Models.ViewModels;
using WebToYen.Repository;
using WebToYen.Areas.Admin.Repository;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace WebToYen.Controllers
{
    public class AccountController : Controller
    {
        private readonly DataContext _dataContext;
        private UserManager<AppUser> _userManager;
        private SignInManager<AppUser> _signInManager;
        private readonly IEmailSender _emailSender;


        public AccountController(UserManager<AppUser> userManager, DataContext context, SignInManager<AppUser> signInManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _dataContext = context;

        }


        public IActionResult Login(string returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl});
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var model = new UpdateAccountViewModel
            {
                FullName = user.UserName,   // hoặc user.FullName nếu bạn có field riêng
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                StreetAddress = user.StreetAddress,
                Ward = user.Ward,
                District = user.District,
                City = user.City
            };

            return View(model); // => Views/Account/Index.cshtml
        }



        //public async Task LoginGoogle()
        //{
        //    await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme,
        //        new AuthenticationProperties
        //        {
        //            RedirectUri = Url.Action("GoogleResponse")
        //        });
        //}

        //public async Task<IActionResult> GoogleResponse()
        //{
        //    var result = await HttpContext.
        //        AuthenticateAsync(GoogleDefaults.AuthenticationScheme);
        //    if (!result.Succeeded)
        //    {
        //        return RedirectToAction("Login");
        //    }
        //    var claims = result.Principal.Identities.FirstOrDefault().Claims.Select(claim => new
        //    {
        //        claim.Issuer,
        //        claim.OriginalIssuer,
        //        claim.Type,
        //        claim.Value
        //    });

        //    //return Json(claims);

        //    var email = claims.FirstOrDefault(c => c.Type == ClaimTypes.Email)?.Value;

        //    string emailName = email.Split('@')[0];
        //    var existingUser = await _userManager.FindByNameAsync(email);

        //    if(existingUser == null)
        //    {
        //        var passwordHasher = new PasswordHasher<AppUser>();
        //        var hashedPassword = passwordHasher.HashPassword(null, "123456789");
        //        var newUser = new AppUser { UserName = emailName, Email = email };

        //        newUser.PasswordHash = hashedPassword;
        //        var createUserResult = await _userManager.CreateAsync(newUser);
        //        if (!createUserResult.Succeeded)
        //        {
        //            TempData["error"] = "Dang ki tai khoan that bai. Vui long thu lai.";
        //            return RedirectToAction("Login", "Acction");

        //        }
        //        else
        //        {
        //            await _signInManager.SignInAsync(newUser, isPersistent: false);
        //            TempData["succes"] = "Dang ki tai khoan thanh cong.";
        //            return RedirectToAction("Index", "Home");
        //        }



        //    }
        //    else
        //    {
        //        await _signInManager.SignInAsync(existingUser, isPersistent: false);
        //    }

        //    return RedirectToAction("Login");
        //}


        [HttpGet]
        public IActionResult LoginGoogle()
        {
            var redirectUrl = Url.Action("GoogleResponse", "Account");
            var properties = _signInManager.ConfigureExternalAuthenticationProperties(
                GoogleDefaults.AuthenticationScheme, redirectUrl);
            return Challenge(properties, GoogleDefaults.AuthenticationScheme);
        }

        [HttpGet]
        public async Task<IActionResult> GoogleResponse()
        {
            var result = await HttpContext.AuthenticateAsync(IdentityConstants.ExternalScheme);
            if (!result.Succeeded)
            {
                TempData["error"] = "Đăng nhập bằng Google thất bại.";
                return RedirectToAction("Login");
            }

            var claimsPrincipal = result.Principal;
            var email = claimsPrincipal.FindFirst(ClaimTypes.Email)?.Value;

            if (email == null)
            {
                TempData["error"] = "Không lấy được email từ Google.";
                return RedirectToAction("Login");
            }

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new AppUser
                {
                    UserName = email.Split('@')[0],
                    Email = email
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    TempData["error"] = "Tạo tài khoản thất bại.";
                    return RedirectToAction("Login");
                }

                var externalLogin = new UserLoginInfo(
                    GoogleDefaults.AuthenticationScheme,
                    claimsPrincipal.FindFirst(ClaimTypes.NameIdentifier).Value,
                    GoogleDefaults.AuthenticationScheme);

                await _userManager.AddLoginAsync(user, externalLogin);

                TempData["success"] = "Đăng ký tài khoản thành công.";
            }

            await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme); // quan trọng

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }




        [HttpGet]
        public async Task<IActionResult> UpdateAccount()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            var model = new UpdateAccountViewModel
            {
                FullName = user.UserName,   // hoặc user.FullName nếu bạn có
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                StreetAddress = user.StreetAddress,
                Ward = user.Ward,
                District = user.District,
                City = user.City
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateAccount(UpdateAccountViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login");

            // Cập nhật thông tin cá nhân
            user.UserName = model.FullName;
            user.Email = model.Email;
            user.PhoneNumber = model.PhoneNumber;
            user.StreetAddress = model.StreetAddress;
            user.Ward = model.Ward;
            user.District = model.District;
            user.City = model.City;

            await _userManager.UpdateAsync(user);

            // Nếu user đổi mật khẩu
            if (!string.IsNullOrEmpty(model.CurrentPassword) && !string.IsNullOrEmpty(model.NewPassword))
            {
                var result = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                if (!result.Succeeded)
                {
                    foreach (var error in result.Errors)
                        ModelState.AddModelError("", error.Description);
                    return View(model);
                }
            }

            TempData["success"] = "Cập nhật tài khoản thành công!";
            return RedirectToAction("UpdateAccount");
        }


        [HttpGet]
        public IActionResult NewPass(string email, string token)
        {
            return View(new ResetPasswordViewModel { Email = email, Token = token });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View("NewPass", model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                TempData["error"] = "Người dùng không tồn tại.";
                return RedirectToAction("Login");
            }

            var result = await _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword);
            if (result.Succeeded)
            {
                TempData["success"] = "Mật khẩu đã được đặt lại thành công.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View("NewPass", model);
        }


        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)// Quen Mat Khau
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
            {
                // Không báo lỗi cụ thể (tránh lộ thông tin)
                TempData["Message"] = "Nếu email tồn tại, hệ thống sẽ gửi liên kết đặt lại mật khẩu.";
                return RedirectToAction("Login");
            }

            // Tạo token reset mật khẩu
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            // Lưu vào DB (nếu bạn thực sự muốn lưu)
            user.Token = token;
            await _userManager.UpdateAsync(user);

            // Tạo link reset
            var resetLink = Url.Action("NewPass", "Account",
                new { email = model.Email, token = token }, Request.Scheme);

            // Gửi email
            await _emailSender.SendEmailAsync(model.Email, "Đặt lại mật khẩu",
                $"Nhấn vào link để đặt lại mật khẩu: <a href='{resetLink}'>Đặt lại mật khẩu</a>");

            TempData["Message"] = "Nếu email tồn tại, hệ thống sẽ gửi liên kết đặt lại mật khẩu.";
            return RedirectToAction("Login");
        }



        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel loginVm)
        {

            if (ModelState.IsValid)
            {
                // Tìm user theo Email
                var user = await _userManager.FindByEmailAsync(loginVm.Email);

                if (user != null)
                {
                    var result = await _signInManager.PasswordSignInAsync(
                        user.UserName, // lấy username từ user
                        loginVm.Password,
                        false,
                        false
                    );

                    if (result.Succeeded)
                    {
                        return Redirect(loginVm.ReturnUrl ?? "/");
                    }
                }
                ModelState.AddModelError("", "Email hoặc Mật Khẩu không đúng.");
            }

            return View(loginVm);
        }


        public IActionResult Register()
        {
            return View();
        }


        public async Task<IActionResult> History() //Gio hang
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var userEmail = User.FindFirstValue(ClaimTypes.Email);

            // ⚠️ Kiểm tra UserId hay Email mới đúng với DB của bạn
            var orders = await _dataContext.Orders
               .Where(od => od.UserId == userId || od.UserEmail == userEmail) // backup nếu UserId null
                .OrderByDescending(od => od.OrderDate)
                .Include(o => o.MomoInfos) 
                .ToListAsync();

            ViewBag.UserEmail = userEmail;

            return View(orders);
        }


        public async Task<IActionResult> CancelOrder(string ordercode)
        {
            if (!User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                var order = await _dataContext.Orders
                    .FirstOrDefaultAsync(o => o.OrderCode == ordercode);

                if (order == null)
                    return NotFound();

                // Chỉ cho hủy khi đang chờ xử lý hoặc đã xác nhận
                if (order.Status == OrderStatus.Pending || order.Status == OrderStatus.Confirmed)
                {
                    order.Status = OrderStatus.Cancelled;
                    _dataContext.Update(order);
                    await _dataContext.SaveChangesAsync();

                    TempData["success"] = "Đơn hàng đã được hủy.";
                }
                else
                {
                    TempData["error"] = "Đơn hàng không thể hủy.";
                }
            }
            catch (Exception)
            {
                return BadRequest("Có lỗi xảy ra khi hủy đơn hàng.");
            }

            return RedirectToAction("History", "Account");
        }





        [HttpPost]
        public async Task<IActionResult>Register(User user)
        {

            if (ModelState.IsValid)
            {
                AppUser newUser = new AppUser { UserName = user.UserName, Email = user.Email };
                IdentityResult result = await _userManager.CreateAsync(newUser, user.Password);

                if (result.Succeeded)
                {
                    TempData["success"] = "Tạo Tài Khoản Thành Công.";
                    return Redirect("/Account/login"); // tra ve dau . Hien thi
                }
                foreach(IdentityError error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);

                }
            }

            return View(user);
        }

        public async Task<IActionResult> Logout(string returnUrl = "/")
        {
            await HttpContext.SignOutAsync();
            await _signInManager.SignOutAsync();
            return Redirect(returnUrl);
        }



    }
}
