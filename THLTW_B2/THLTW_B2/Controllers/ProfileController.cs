using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using THLTW_B2.Models;

namespace THLTW_B2.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public ProfileController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        // GET: /Profile
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Không tìm thấy người dùng với ID '{_userManager.GetUserId(User)}'.");
            }

            var model = new UserProfilePageViewModel
            {
                Profile = new ProfileViewModel
                {
                    Email = user.Email,
                    FullName = user.FullName,
                    Address = user.Address,
                    Age = user.Age,
                    PhoneNumber = user.PhoneNumber
                },
                ChangePassword = new ChangePasswordViewModel()
            };

            return View(model);
        }

        // POST: /Profile/UpdateInfo
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo(UserProfilePageViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Không tìm thấy người dùng.");
            }

            // Bind email since it's read-only in the form but we need it for display if redisplayed
            model.Profile.Email = user.Email;

            // We only validate the Profile sub-model for this action
            if (ModelState.IsValid)
            {
                user.FullName = model.Profile.FullName;
                user.Address = model.Profile.Address;
                user.Age = model.Profile.Age;
                user.PhoneNumber = model.Profile.PhoneNumber;

                var result = await _userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Cập nhật thông tin cá nhân thành công!";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // If we got here, something failed, reload the change password section state and redisplay
            TempData["ErrorMessage"] = "Cập nhật thông tin cá nhân thất bại. Vui lòng kiểm tra lại thông tin.";
            model.ChangePassword = new ChangePasswordViewModel();
            return View("Index", model);
        }

        // POST: /Profile/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(UserProfilePageViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
            {
                return NotFound($"Không tìm thấy người dùng.");
            }

            // Re-populate profile data for display in case of validation failures
            model.Profile = new ProfileViewModel
            {
                Email = user.Email,
                FullName = user.FullName,
                Address = user.Address,
                Age = user.Age,
                PhoneNumber = user.PhoneNumber
            };

            // We manually validate the ChangePassword fields
            if (string.IsNullOrEmpty(model.ChangePassword.OldPassword))
            {
                ModelState.AddModelError("ChangePassword.OldPassword", "Mật khẩu hiện tại không được để trống.");
            }
            if (string.IsNullOrEmpty(model.ChangePassword.NewPassword) || model.ChangePassword.NewPassword.Length < 6)
            {
                ModelState.AddModelError("ChangePassword.NewPassword", "Mật khẩu mới phải có ít nhất 6 ký tự.");
            }
            if (model.ChangePassword.NewPassword != model.ChangePassword.ConfirmPassword)
            {
                ModelState.AddModelError("ChangePassword.ConfirmPassword", "Xác nhận mật khẩu mới không khớp.");
            }

            if (ModelState.IsValid)
            {
                var result = await _userManager.ChangePasswordAsync(user, model.ChangePassword.OldPassword, model.ChangePassword.NewPassword);
                if (result.Succeeded)
                {
                    await _signInManager.RefreshSignInAsync(user);
                    TempData["SuccessMessage"] = "Thay đổi mật khẩu thành công!";
                    return RedirectToAction(nameof(Index));
                }

                foreach (var error in result.Errors)
                {
                    // Translate common errors
                    string description = error.Description;
                    if (error.Code == "PasswordMismatch")
                    {
                        description = "Mật khẩu hiện tại không chính xác.";
                    }
                    ModelState.AddModelError(string.Empty, description);
                }
            }

            TempData["ErrorMessage"] = "Thay đổi mật khẩu thất bại. Vui lòng kiểm tra lại lỗi bên dưới.";
            return View("Index", model);
        }
    }

    public class UserProfilePageViewModel
    {
        public ProfileViewModel Profile { get; set; }
        public ChangePasswordViewModel ChangePassword { get; set; }
    }

    public class ProfileViewModel
    {
        public string Email { get; set; }

        [Required(ErrorMessage = "Họ và tên không được để trống.")]
        [Display(Name = "Họ và tên")]
        public string FullName { get; set; }

        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Display(Name = "Tuổi")]
        public string Age { get; set; }

        [Display(Name = "Số điện thoại")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ.")]
        public string PhoneNumber { get; set; }
    }

    public class ChangePasswordViewModel
    {
        [Required(ErrorMessage = "Mật khẩu hiện tại không được để trống.")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu hiện tại")]
        public string OldPassword { get; set; }

        [Required(ErrorMessage = "Mật khẩu mới không được để trống.")]
        [StringLength(100, ErrorMessage = "Mật khẩu mới phải từ {2} đến {1} ký tự.", MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu mới")]
        public string NewPassword { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Xác nhận mật khẩu mới")]
        [Compare("NewPassword", ErrorMessage = "Mật khẩu mới và xác nhận mật khẩu không khớp.")]
        public string ConfirmPassword { get; set; }
    }
}
