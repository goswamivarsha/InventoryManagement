using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public AccountController(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
        }

        // LOGIN GET
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // LOGIN POST
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            string username,
            string password,
            bool rememberMe = false)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Username and password are required.";
                return View();
            }

            var user = await _userManager.FindByNameAsync(username);

            if (user == null)
                user = await _userManager.FindByEmailAsync(username);

            if (user == null)
            {
                ViewBag.Error = "Invalid username or password.";
                return View();
            }

            // Verify password without creating an authentication cookie first.
            var result = await _signInManager.CheckPasswordSignInAsync(
                user,
                password,
                lockoutOnFailure: false
            );

            if (result.Succeeded)
            {
                // Clear any previous login session.
                await _signInManager.SignOutAsync();

                // Create a fresh authentication cookie using current database roles.
                await _signInManager.SignInAsync(
                    user,
                    isPersistent: rememberMe
                );

                return RedirectToAction("Index", "Home");
            }

            if (result.IsLockedOut)
                ViewBag.Error = "Your account is locked.";
            else
                ViewBag.Error = "Invalid username or password.";

            return View();
        }

        // REGISTER GET
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Home");

            return View();
        }

        // REGISTER POST
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(
            string username,
            string email,
            string password,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewBag.Error = "Username is required.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Email is required.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "Password is required.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please confirm your password.";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Passwords do not match.";
                return View();
            }

            if (await _userManager.FindByNameAsync(username) != null)
            {
                ViewBag.Error = "This username is already registered.";
                return View();
            }

            if (await _userManager.FindByEmailAsync(email) != null)
            {
                ViewBag.Error = "This email is already registered.";
                return View();
            }

            // New registrations always receive the User role.
            if (!await _roleManager.RoleExistsAsync("User"))
            {
                ViewBag.Error = "User role is not configured. Please contact administrator.";
                return View();
            }

            var user = new IdentityUser
            {
                UserName = username,
                Email = email
            };

            var result = await _userManager.CreateAsync(user, password);

            if (result.Succeeded)
            {
                var roleResult = await _userManager.AddToRoleAsync(
                    user,
                    "User"
                );

                if (!roleResult.Succeeded)
                {
                    await _userManager.DeleteAsync(user);

                    foreach (var error in roleResult.Errors)
                        ModelState.AddModelError("", error.Description);

                    ViewBag.Error = "Unable to assign User role.";
                    return View();
                }

                TempData["SuccessMessage"] =
                    "Account created successfully. Please login.";

                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            ViewBag.Error =
                "Unable to create account. Please check the entered information.";

            return View();
        }

        // PROFILE GET
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            ViewBag.UserRoles = string.Join(
                ", ",
                await _userManager.GetRolesAsync(user)
            );

            return View(user);
        }

        // EDIT PROFILE GET
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }

        // EDIT PROFILE POST
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(
            string userName,
            string email)
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            if (string.IsNullOrWhiteSpace(userName))
            {
                ViewBag.Error = "Username is required.";
                return View(user);
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                ViewBag.Error = "Email is required.";
                return View(user);
            }

            var existingUser =
                await _userManager.FindByNameAsync(userName);

            if (existingUser != null && existingUser.Id != user.Id)
            {
                ViewBag.Error = "This username is already taken.";
                return View(user);
            }

            var existingEmail =
                await _userManager.FindByEmailAsync(email);

            if (existingEmail != null && existingEmail.Id != user.Id)
            {
                ViewBag.Error = "This email is already registered.";
                return View(user);
            }

            user.UserName = userName;
            user.Email = email;

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);

                TempData["SuccessMessage"] =
                    "Profile updated successfully.";

                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(user);
        }

        // CHANGE PASSWORD GET
        [Authorize]
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        // CHANGE PASSWORD POST
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(
            string currentPassword,
            string newPassword,
            string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(currentPassword))
            {
                ViewBag.Error = "Current password is required.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                ViewBag.Error = "New password is required.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                ViewBag.Error = "Please confirm your new password.";
                return View();
            }

            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "New passwords do not match.";
                return View();
            }

            if (currentPassword == newPassword)
            {
                ViewBag.Error =
                    "New password must be different from current password.";

                return View();
            }

            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login");

            var result = await _userManager.ChangePasswordAsync(
                user,
                currentPassword,
                newPassword
            );

            if (result.Succeeded)
            {
                await _signInManager.RefreshSignInAsync(user);

                TempData["SuccessMessage"] =
                    "Password changed successfully.";

                return RedirectToAction("Profile");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            ViewBag.Error =
                "Unable to change password. Please check your current password and password requirements.";

            return View();
        }

        // LOGOUT
        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            TempData["SuccessMessage"] =
                "You have been logged out successfully.";

            return RedirectToAction("Login");
        }

        // ACCESS DENIED
        [Authorize]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public IActionResult ResetRahulPassword()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetRahulPassword(
            string newPassword,
            string confirmPassword,
            [FromServices] UserManager<IdentityUser> userManager)
        {
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match.");
                return View();
            }

            var user = await userManager.FindByNameAsync("rahul");

            if (user == null)
            {
                ModelState.AddModelError("", "Rahul account not found.");
                return View();
            }

            if (!await userManager.IsInRoleAsync(user, "User"))
            {
                ModelState.AddModelError("", "Rahul does not have the User role.");
                return View();
            }

            var token = await userManager.GeneratePasswordResetTokenAsync(user);

            var result = await userManager.ResetPasswordAsync(
                user, token, newPassword);

            if (result.Succeeded)
            {
                TempData["ResetMessage"] = "Rahul password reset successfully!";
                return RedirectToAction(nameof(ResetRahulPassword));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }

            return View();
        }
    }
}
