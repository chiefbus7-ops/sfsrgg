using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Inspinia.Models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Imaging;
using Glory77.Services;
using Glory77.Models;
using Inspinia.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System;

namespace Inspinia.Controllers
{
    public class Auth2Controller : Controller
    {
        private readonly IUserService _userService;
        private readonly AdminPermissionsService _adminPermissionsService;
        private readonly IWebHostEnvironment _env;

        public Auth2Controller(IUserService userService, AdminPermissionsService adminPermissionsService, IWebHostEnvironment env)
        {
            _userService = userService;
            _adminPermissionsService = adminPermissionsService;
            _env = env;
        }

        // GET: Auth2/SignIn
        public IActionResult SignIn(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: Auth2/SignIn
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignIn(LoginViewModel model, string? returnUrl = null)
        {
            if (ModelState.IsValid)
            {
                var authResult = await AuthenticateUserAsync(model);
                
                if (authResult.Success)
                {
                    // Redirect to returnUrl if provided, otherwise to dashboard
                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {
                        // Redirect to dashboard
                        return RedirectToAction("Index1", "Dashboards");
                    }
                }
                
                // If authentication failed
                ModelState.AddModelError(string.Empty, authResult.ErrorMessage);
            }
            
            ViewData["ReturnUrl"] = returnUrl;
            return View(model);
        }

        // POST: Auth2/SignInJson - for AJAX requests
        [HttpPost]
        public async Task<IActionResult> SignInJson([FromBody] CustomLoginViewModel customModel)
        {
            try
            {
                Console.WriteLine($"Received SignInJson request");
                if (customModel == null)
                {
                    Console.WriteLine($"CustomLoginViewModel is null");
                    return Json(new { success = false, message = "Invalid request data" });
                }
                
                Console.WriteLine($"CustomModel Email: {customModel.Email}");
                Console.WriteLine($"CustomModel Password: {customModel.Password}");
                Console.WriteLine($"CustomModel UserType: {customModel.UserType}");
                Console.WriteLine($"CustomModel UserTypeInt: {customModel.UserTypeInt}");
                
                // Convert custom model to regular LoginViewModel
                var model = customModel.ToLoginViewModel();
                
                Console.WriteLine($"Converted model Email: {model.Email}");
                Console.WriteLine($"Converted model Password: {model.Password}");
                Console.WriteLine($"Converted model UserType: {model.UserType}");
                
                if (ModelState.IsValid)
                {
                    var authResult = await AuthenticateUserAsync(model);
                    
                    if (authResult.Success)
                    {
                        return Json(new { 
                            success = true, 
                            message = "تم تسجيل الدخول بنجاح!",
                            redirectUrl = Url.Action("Index1", "Dashboards")
                        });
                    }
                    
                    // If authentication failed
                    Console.WriteLine($"Authentication failed: {authResult.ErrorMessage}");
                    return Json(new { success = false, message = authResult.ErrorMessage });
                }
                
                // If model is invalid
                var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                Console.WriteLine($"Model state invalid: {string.Join(", ", errors)}");
                return Json(new { success = false, message = string.Join(", ", errors) });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SignInJson error: {ex.Message}");
                return Json(new { success = false, message = "حدث خطأ غير متوقع أثناء تسجيل الدخول. يرجى المحاولة مرة أخرى." });
            }
        }

        // Direct login for testing - bypasses all UI validation
        [HttpGet]
        public async Task<IActionResult> DirectLogin()
        {
            var model = new LoginViewModel
            {
                Email = "admin@glory77.com",
                Password = "Admin@2024!",
                UserType = UserRole.مدير
            };
            
            var authResult = await AuthenticateUserAsync(model);
            
            if (authResult.Success)
            {
                return RedirectToAction("Index1", "Dashboards");
            }
            
            return Content($"Login failed: {authResult.ErrorMessage}");
        }

        // Test authentication directly
        [HttpGet]
        public async Task<IActionResult> TestAuth(string email = "admin@glory77.com", string password = "Admin@2024!")
        {
            try
            {
                var user = await _userService.AuthenticateAsync(email, password);
                if (user != null)
                {
                    return Content($"Authentication successful!\nUser: {user.FullName}\nEmail: {user.Email}\nRole: {user.Role.GetDisplayName()}");
                }
                else
                {
                    return Content("Authentication failed. User not found or password incorrect.");
                }
            }
            catch (Exception ex)
            {
                return Content($"Authentication error: {ex.Message}\nInner Exception: {ex.InnerException?.Message}");
            }
        }

        // Test login action for development - bypasses captcha
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TestLogin(string email, string password, UserRole userType)
        {
            var model = new LoginViewModel
            {
                Email = email,
                Password = password,
                UserType = userType
            };
            
            var authResult = await AuthenticateUserAsync(model);
            
            if (authResult.Success)
            {
                return RedirectToAction("Index1", "Dashboards");
            }
            
            ModelState.AddModelError(string.Empty, authResult.ErrorMessage);
            return View("SignIn", model);
        }

        // Helper method to create a default admin user (for development only)
        [HttpGet]
        public async Task<IActionResult> CreateDefaultAdmin()
        {
            // Check if admin user already exists
            var existingAdmin = await _userService.GetUserByEmailAsync("admin@glory77.com");
            if (existingAdmin != null)
            {
                return Content("Admin user already exists");
            }

            // Create new admin user
            var newUser = new Glory77.Models.User
            {
                FullName = "System Administrator",
                Email = "admin@glory77.com",
                Role = UserRole.مدير, // Admin role
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                IsEmailVerified = true,
                IsPhoneVerified = true
            };

            // Password for the admin user
            string password = "Admin@2024!";

            try
            {
                // Create the user
                var createdUser = await _userService.CreateUserAsync(newUser, password);
                
                return Content($"Admin user created successfully!\n" +
                              $"User ID: {createdUser.Id}\n" +
                              $"Full Name: {createdUser.FullName}\n" +
                              $"Email: {createdUser.Email}\n" +
                              $"Role: {createdUser.Role.GetDisplayName()}\n" +
                              $"Password: {password}\n" +
                              $"Login URL: http://localhost:5005/Auth2/SignIn");
            }
            catch (Exception ex)
            {
                return Content($"Error creating admin user: {ex.Message}\nInner: {ex.InnerException?.Message}");
            }
        }

        // Reset password for existing user
        [HttpGet]
        public async Task<IActionResult> ResetAdminPassword(string email = "admin@glory77.com", string newPassword = "Admin@2024!")
        {
            try
            {
                var user = await _userService.GetUserByEmailAsync(email);
                if (user == null)
                {
                    return Content($"User with email {email} not found.");
                }
                
                // Update password
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
                var result = await _userService.UpdateUserAsync(user);
                
                if (result)
                {
                    return Content($"Password reset successfully for user {email}.");
                }
                else
                {
                    return Content($"Failed to reset password for user {email}.");
                }
            }
            catch (Exception ex)
            {
                return Content($"Error resetting password: {ex.Message}\nInner Exception: {ex.InnerException?.Message}");
            }
        }

        // Test database connection and create new admin user
        [HttpGet]
        public async Task<IActionResult> CreateNewAdmin(string email = "newadmin@glory77.com", string password = "Admin@2024!", string fullName = "New System Administrator")
        {
            try
            {
                // Test database connection by listing users
                var users = await _userService.GetAllUsersAsync();
                
                // Check if user already exists
                var existingUser = await _userService.GetUserByEmailAsync(email);
                if (existingUser != null)
                {
                    return Content($"User with email {email} already exists. Total users in database: {users.Count}");
                }
                
                // Create new admin user
                var newUser = new Glory77.Models.User
                {
                    FullName = fullName,
                    Email = email,
                    Role = UserRole.مدير, // Admin role
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    IsEmailVerified = true,
                    IsPhoneVerified = true
                };
                
                var createdUser = await _userService.CreateUserAsync(newUser, password);
                
                return Content($"New admin user created successfully!\n" +
                              $"User ID: {createdUser.Id}\n" +
                              $"Full Name: {createdUser.FullName}\n" +
                              $"Email: {createdUser.Email}\n" +
                              $"Role: {createdUser.Role.GetDisplayName()}\n" +
                              $"Total users in database: {users.Count + 1}");
            }
            catch (Exception ex)
            {
                return Content($"Error: {ex.Message}\nInner Exception: {ex.InnerException?.Message}");
            }
        }
        
        // Test database connection
        [HttpGet]
        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                var result = $"Database connection successful!\nTotal users in database: {users.Count}\n\n";
                
                foreach (var user in users)
                {
                    result += $"ID: {user.Id}, Name: {user.FullName}, Email: {user.Email}, Role: {user.Role.GetDisplayName()}\n";
                }
                
                return Content(result);
            }
            catch (Exception ex)
            {
                return Content($"Database connection failed: {ex.Message}\nInner Exception: {ex.InnerException?.Message}");
            }
        }

        // Helper method to list all users (for development only)
        [HttpGet]
        public async Task<IActionResult> ListUsers()
        {
            try
            {
                var users = await _userService.GetAllUsersAsync();
                
                var userList = "Users in the system:\n\n";
                foreach (var user in users)
                {
                    userList += $"ID: {user.Id}\n" +
                               $"Full Name: {user.FullName}\n" +
                               $"Email: {user.Email}\n" +
                               $"Role: {user.Role.GetDisplayName()}\n" +
                               $"Active: {user.IsActive}\n" +
                               $"Created: {user.CreatedAt}\n" +
                               "------------------------\n";
                }
                
                return Content(userList);
            }
            catch (Exception ex)
            {
                return Content($"Error listing users: {ex.Message}");
            }
        }

        // Helper method to convert integer to UserRole enum
        private UserRole ConvertIntToUserRole(int userTypeInt)
        {
            return userTypeInt switch
            {
                1 => UserRole.موظف,
                2 => UserRole.عميل,
                3 => UserRole.مدير,
                4 => UserRole.وكيل,
                5 => UserRole.مزود,
                _ => UserRole.عميل // Default to client
            };
        }

        // Helper method to authenticate user and avoid code duplication
        private async Task<AuthenticationResult> AuthenticateUserAsync(LoginViewModel model)
        {
            try
            {
                // Authenticate user using the database
                var user = await _userService.AuthenticateAsync(model.Email, model.Password);
                
                if (user == null)
                {
                    return new AuthenticationResult { Success = false, ErrorMessage = "بيانات تسجيل الدخول غير صحيحة." };
                }

                // Check if user type matches the selected type
                if (user.Role != model.UserType)
                {
                    return new AuthenticationResult { Success = false, ErrorMessage = "نوع المستخدم المحدد لا يتطابق مع نوع حسابك." };
                }

                // Create claims for the authenticated user
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.FullName),
                    new Claim(ClaimTypes.Email, user.Email),
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.Role, user.Role.GetEnglishName()),
                    new Claim("UserType", model.UserType.ToString()),
                    new Claim("IsSystemAdmin", _adminPermissionsService.IsSystemAdmin(user.Role).ToString())
                };

                // Add admin permissions if user is system admin
                if (_adminPermissionsService.IsSystemAdmin(user.Role))
                {
                    claims.Add(new Claim("HasAdminPermissions", "true"));
                    claims.Add(new Claim("AdminLevel", "SystemAdmin"));
                }

                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                // Sign in the user
                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                // Store user name and type in temp data
                TempData["UserName"] = user.FullName;
                TempData["UserType"] = model.UserType.ToString();
                TempData["UserRole"] = user.Role.ToString();

                return new AuthenticationResult { Success = true };
            }
            catch (NpgsqlException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"[Auth] Database connection error: {ex.Message}. Inner: {inner}");
                return new AuthenticationResult { Success = false, ErrorMessage = "تعذر الاتصال بقاعدة البيانات. تأكد من إعدادات الاتصال وتشغيل قاعدة البيانات." };
            }
            catch (DbUpdateException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"[Auth] Database update error: {ex.Message}. Inner: {inner}");
                return new AuthenticationResult { Success = false, ErrorMessage = "حدث خطأ أثناء الوصول لقاعدة البيانات. يرجى المحاولة مرة أخرى." };
            }
            catch (InvalidOperationException ex)
            {
                var inner = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine($"[Auth] Database invalid/connection failed: {ex.Message}. Inner: {inner}");
                return new AuthenticationResult { Success = false, ErrorMessage = "تعذر الاتصال بقاعدة البيانات. تأكد من إعدادات الاتصال وتشغيل قاعدة البيانات." };
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message ?? "";
                Console.WriteLine($"[Auth] Authentication error: {ex.Message}. Inner: {inner}. Stack: {ex.StackTrace}");
                return new AuthenticationResult { Success = false, ErrorMessage = "حدث خطأ غير متوقع أثناء تسجيل الدخول." };
            }
        }

        // GET: Auth2/SignUp
        public IActionResult SignUp()
        {
            return View();
        }

        // POST: Auth2/SignUp
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(RegistrationViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if user already exists
                var existingUser = await _userService.GetUserByEmailAsync(model.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "البريد الإلكتروني مسجل بالفعل");
                    return View(model);
                }

                // Validate phone number format
                if (!string.IsNullOrEmpty(model.PhoneNumber))
                {
                    // Here you could add more specific phone number validation
                    // For now, we'll just ensure they're not empty
                    if (!model.PhoneNumber.All(c => char.IsDigit(c) || c == '-' || c == ' '))
                    {
                        ModelState.AddModelError("PhoneNumber", "رقم الهاتف يجب أن يحتوي على أرقام فقط");
                        return View(model);
                    }
                }

                string? uploadedPath = null;
                if (model.DocumentImage != null && model.DocumentImage.Length > 0)
                {
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf" };
                    var fileExtension = Path.GetExtension(model.DocumentImage.FileName).ToLowerInvariant();
                    
                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        ModelState.AddModelError("DocumentImage", "نوع الملف غير مدعوم. يرجى تحميل ملف من نوع JPG, PNG, أو PDF.");
                        return View(model);
                    }
                    
                    if (model.DocumentImage.Length > 5 * 1024 * 1024)
                    {
                        ModelState.AddModelError("DocumentImage", "حجم الملف كبير جداً. الحد الأقصى هو 5 ميجابايت.");
                        return View(model);
                    }
                    var baseName = Path.GetFileNameWithoutExtension(model.DocumentImage.FileName);
                    var safeName = new string(baseName.Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
                    if (string.IsNullOrWhiteSpace(safeName)) safeName = "document";
                    var fileName = $"{safeName}_{DateTime.UtcNow:yyyyMMddHHmmssfff}{fileExtension}";
                    var uploadsDir = Path.Combine(_env.WebRootPath, "uploads", "documents");
                    Directory.CreateDirectory(uploadsDir);
                    var filePath = Path.Combine(uploadsDir, fileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.DocumentImage.CopyToAsync(stream);
                    }
                    uploadedPath = $"/uploads/documents/{fileName}";
                }
                else
                {
                    ModelState.AddModelError("DocumentImage", "صورة الوثيقة مطلوبة");
                    return View(model);
                }

                // Create new user
                var newUser = new Glory77.Models.User
                {
                    FullName = model.FullName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    Role = UserRole.عميل, // Default role for new registrations
                    IsActive = true,
                    IsEmailVerified = false,
                    IsPhoneVerified = false,
                    CreatedAt = DateTime.UtcNow,
                    BusinessType = model.BusinessType,
                    DocumentType = model.DocumentType
                };

                if (!string.IsNullOrEmpty(uploadedPath))
                {
                    newUser.DocumentImagePath = uploadedPath;
                }

                // Create user using UserService
                await _userService.CreateUserAsync(newUser, model.Password);

                // Redirect to success page or sign in page
                return RedirectToAction("SuccessMail", "Auth2");
            }

            // If we got this far, something failed, redisplay form
            return View(model);
        }

        public IActionResult LoginPin() => View();

        /// <summary>Lock screen page. Shown when session is locked; user must enter PIN to unlock.</summary>
        [Authorize]
        [HttpGet]
        public IActionResult LockScreen(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl ?? Url.Action("Index1", "Dashboards");
            return View();
        }

        private int? GetCurrentUserId()
        {
            var id = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return int.TryParse(id, out var uid) ? uid : null;
        }

        /// <summary>API: Check if current user has a lock screen PIN set.</summary>
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> HasLockPin()
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Json(new { success = false, hasPin = false });
            var hasPin = await _userService.HasLockScreenPinAsync(userId.Value);
            return Json(new { success = true, hasPin });
        }

        /// <summary>API: Set lock screen PIN (for new users or users without PIN).</summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SetLockPin([FromBody] SetLockPinRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Pin))
                return Json(new { success = false, message = "يرجى إدخال الرمز." });
            if (request.Pin.Length < 4)
                return Json(new { success = false, message = "الرمز يجب أن يكون 4 أحرف أو أرقام على الأقل." });
            if (request.Pin != request.ConfirmPin)
                return Json(new { success = false, message = "تأكيد الرمز غير مطابق." });
            var userId = GetCurrentUserId();
            if (userId == null)
                return Json(new { success = false, message = "غير مصرح." });
            var ok = await _userService.SetLockScreenPinAsync(userId.Value, request.Pin);
            return Json(ok ? new { success = true } : new { success = false, message = "فشل حفظ الرمز." });
        }

        /// <summary>API: Verify PIN and lock the screen (set session, then redirect to LockScreen).</summary>
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> VerifyAndLock([FromBody] VerifyLockPinRequest request)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Json(new { success = false, message = "غير مصرح." });
            var pin = request?.Pin?.Trim() ?? "";
            var hasPin = await _userService.HasLockScreenPinAsync(userId.Value);
            if (hasPin)
            {
                if (string.IsNullOrEmpty(pin))
                    return Json(new { success = false, message = "يرجى إدخال رمز القفل." });
                if (!await _userService.VerifyLockScreenPinAsync(userId.Value, pin))
                    return Json(new { success = false, message = "رمز القفل غير صحيح." });
            }
            HttpContext.Session.SetString("ScreenLocked", "1");
            var lockUrl = Url.Action("LockScreen", "Auth2");
            return Json(new { success = true, redirectUrl = lockUrl });
        }

        /// <summary>API: Verify PIN and unlock (clear session). Used by LockScreen form.</summary>
        [HttpPost]
        public async Task<IActionResult> VerifyLockPin([FromBody] VerifyLockPinRequest request, [FromQuery] string? returnUrl = null)
        {
            var userId = GetCurrentUserId();
            if (userId == null)
                return Json(new { success = false, message = "غير مصرح." });
            var pin = request?.Pin?.Trim() ?? "";
            if (string.IsNullOrEmpty(pin))
                return Json(new { success = false, message = "يرجى إدخال رمز القفل." });
            if (!await _userService.VerifyLockScreenPinAsync(userId.Value, pin))
                return Json(new { success = false, message = "رمز القفل غير صحيح." });
            HttpContext.Session.Remove("ScreenLocked");
            var redirect = !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
                ? returnUrl
                : Url.Action("Index1", "Dashboards");
            return Json(new { success = true, redirectUrl = redirect });
        }

        public IActionResult TwoFactor() => View();
        public IActionResult ResetPass() => View();
        public IActionResult DeleteAccount() => View();
        public IActionResult NewPass() => View();
        public IActionResult SuccessMail() => View();

        // Logout action
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("SignIn");
        }

        // Captcha action
        public IActionResult Captcha()
        {
            string code = Guid.NewGuid().ToString("N").Substring(0, 6).ToUpper();
#pragma warning disable CA1416 // Validate platform compatibility
            using (Bitmap bmp = new Bitmap(150, 50))
            using (Graphics g = Graphics.FromImage(bmp))
            using (MemoryStream ms = new MemoryStream())
            {
                g.Clear(Color.LightGray);
                using (Font font = new Font("Tahoma", 24, FontStyle.Bold))
                {
                    g.DrawString(code, font, Brushes.Black, 10, 5);
                }
                bmp.Save(ms, ImageFormat.Png);
                return File(ms.ToArray(), "image/png");
            }
#pragma warning restore CA1416 // Validate platform compatibility
        }

        // Detailed test for SignInJson
        [HttpPost]
        public async Task<IActionResult> TestSignInJson([FromBody] LoginViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return Content("Model is null");
                }
                
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage);
                    return Content($"Model state invalid: {string.Join(", ", errors)}");
                }
                
                var authResult = await AuthenticateUserAsync(model);
                
                if (authResult.Success)
                {
                    return Content("Authentication successful");
                }
                else
                {
                    return Content($"Authentication failed: {authResult.ErrorMessage}");
                }
            }
            catch (Exception ex)
            {
                return Content($"Exception in TestSignInJson: {ex.Message}\nInner Exception: {ex.InnerException?.Message}\nStack Trace: {ex.StackTrace}");
            }
        }
    }

    public class SetLockPinRequest
    {
        public string? Pin { get; set; }
        public string? ConfirmPin { get; set; }
    }

    public class VerifyLockPinRequest
    {
        public string? Pin { get; set; }
    }
}