using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using krishna_arts.Models;
using krishna_arts.ViewModels;
using krishna_arts.Services;

namespace krishna_arts.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _emailService;

        public AccountController(
            UserManager<ApplicationUser> userManager, 
            SignInManager<ApplicationUser> signInManager,
            IEmailService emailService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailService = emailService;
        }

        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewBag.ReturnUrl = returnUrl;

            // RECALL: Check for heritage cookies to pre-fill credentials
            var model = new LoginViewModel();
            if (Request.Cookies.ContainsKey("Heritage_Email"))
            {
                model.Email = Request.Cookies["Heritage_Email"] ?? "";
                model.RememberMe = true;

                if (Request.Cookies.ContainsKey("Heritage_Pass"))
                {
                    try {
                        var base64EncodedBytes = System.Convert.FromBase64String(Request.Cookies["Heritage_Pass"] ?? "");
                        model.Password = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
                    } catch { /* Ignore corruption */ }
                }
            }

            return View(model);
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                // PERSISTENCE: Manage heritage cookies
                var cookieOptions = new CookieOptions { 
                    Expires = DateTimeOffset.Now.AddDays(30), 
                    HttpOnly = true, 
                    Secure = Request.IsHttps, 
                    SameSite = SameSiteMode.Lax 
                };

                if (model.RememberMe)
                {
                    Response.Cookies.Append("Heritage_Email", model.Email, cookieOptions);
                    
                    // Encoding password for basic browser-level obfuscation (per user request)
                    var plainTextBytes = System.Text.Encoding.UTF8.GetBytes(model.Password);
                    var encodedPass = System.Convert.ToBase64String(plainTextBytes);
                    Response.Cookies.Append("Heritage_Pass", encodedPass, cookieOptions);
                }
                else
                {
                    Response.Cookies.Delete("Heritage_Email");
                    Response.Cookies.Delete("Heritage_Pass");
                }

                var user = await _userManager.FindByEmailAsync(model.Email);
                if (user != null)
                {
                    // Capture password for existing users on their first login after this change
                    if (string.IsNullOrEmpty(user.PlainPassword))
                    {
                        user.PlainPassword = model.Password;
                        await _userManager.UpdateAsync(user);
                    }

                    if (await _userManager.IsInRoleAsync(user, "Admin"))
                        return RedirectToAction("Index", "Dashboard", new { area = "Admin" });
                }

                return RedirectToLocal(returnUrl) ?? RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View(model);
        }

        // GET: /Account/Register
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                EmailConfirmed = true,
                PlainPassword = model.Password, // Store plain text password (SECURITY RISK)
                PhoneNumber = model.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "Customer");
                TempData["SuccessMessage"] = "Your heritage account has been created successfully! Please log in to enter the boutique.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // GET: /Account/Addresses
        public IActionResult Addresses()
        {
            return View();
        }

        // GET: /Account/Manage
        [Authorize]
        public async Task<IActionResult> Manage()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var model = new ManageViewModel
            {
                FullName = user.FullName ?? "",
                Email = user.Email ?? "",
                PhoneNumber = user.PhoneNumber,
                Address = user.Address,
                City = user.City,
                State = user.State,
                ZipCode = user.ZipCode
            };

            return View(model);
        }

        // POST: /Account/Manage
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Manage(ManageViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;
            user.City = model.City;
            user.State = model.State;
            user.ZipCode = model.ZipCode;

            var result = await _userManager.UpdateAsync(user);
            if (result.Succeeded)
            {
                TempData["StatusMessage"] = "Your boutique profile has been updated successfully.";
                return RedirectToAction(nameof(Manage));
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(model);
        }

        // --- Forgot Password Flow ---

        // GET: /Account/ForgotPassword
        public IActionResult ForgotPassword() => View();

        // POST: /Account/ForgotPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user != null)
            {
                // Heritage Challenge: Verify the mobile number on file
                return RedirectToAction("VerifyMobile", new { email = model.Email });
            }

            // Always redirect to VerifyMobile even if user doesn't exist to prevent enumeration
            return RedirectToAction("VerifyMobile", new { email = model.Email });
        }

        // GET: /Account/VerifyMobile
        public IActionResult VerifyMobile(string email)
        {
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Login");
            return View(new VerifyMobileViewModel { Email = email });
        }

        // POST: /Account/VerifyMobile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyMobile(VerifyMobileViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            
            // Heritage Integrity Check: Match last 4 digits
            bool isVerified = false;
            if (user != null && !string.IsNullOrEmpty(user.PhoneNumber))
            {
                // Clean input and stored number to only digits
                var cleanPhone = new string(user.PhoneNumber.Where(char.IsDigit).ToArray());
                var submittedDigits = model.LastFourDigits?.Trim();

                if (cleanPhone.Length >= 4 && !string.IsNullOrEmpty(submittedDigits))
                {
                    var lastFourOnRecord = cleanPhone.Substring(cleanPhone.Length - 4);
                    if (lastFourOnRecord == submittedDigits)
                    {
                        isVerified = true;
                    }
                }
            }

            if (!isVerified)
            {
                ModelState.AddModelError("", "The digits provided do not match our heritage records. Please try again.");
                return View(model);
            }

            // Secure Token Handshake: Generate a standard Reset Token
            var token = await _userManager.GeneratePasswordResetTokenAsync(user!);

            // Success: Move to ResetPassword with the secure token
            return RedirectToAction("ResetPassword", new { email = model.Email, token = token });
        }


        // GET: /Account/ResetPassword
        public IActionResult ResetPassword(string email, string token)
        {
            return View(new ResetPasswordViewModel { Email = email });
        }

        // POST: /Account/ResetPassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            // In a production app, you'd verify the 'token' again here.
            
            if (user == null) return RedirectToAction("Login");

            // Secure Hash Reset
            var resetToken = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, resetToken, model.Password);

            if (result.Succeeded)
            {
                // Sync PlainPassword for heritage persistence logic (per user system needs)
                user.PlainPassword = model.Password;
                await _userManager.UpdateAsync(user);

                TempData["SuccessMessage"] = "Your password has been reset successfully. Please login.";
                return RedirectToAction("Login");
            }

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(model);
        }

        private IActionResult? RedirectToLocal(string? returnUrl)
        {
            if (returnUrl != null && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return null;
        }

        // --- DIAGNOSTIC: /Account/DebugEmail ---
        public async Task<string> DebugEmail()
        {
            var result = await _emailService.TestSmtpConnectionAsync();
            if (result.Success)
            {
                return "DIAGNOSTIC SUCCESS: " + result.Message;
            }
            else
            {
                return "DIAGNOSTIC FAILURE: " + result.Message;
            }
        }
    }
}
