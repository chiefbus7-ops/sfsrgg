using Microsoft.AspNetCore.Mvc;
using Glory77.Data;
using Glory77.Models;
using Glory77.Services;

namespace Glory77.Controllers
{
    public class SystemSetupController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserService _userService;

        public SystemSetupController(ApplicationDbContext context, IUserService userService)
        {
            _context = context;
            _userService = userService;
        }

        /// <summary>
        /// صفحة إعداد النظام
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// إنشاء مدير النظام
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateSystemAdmin()
        {
            try
            {
                // التحقق من وجود مدير نظام مسبقاً
                var existingAdmin = _context.Users
                    .FirstOrDefault(u => u.Role == UserRole.مدير && u.Email == "admin@glory77.com");

                if (existingAdmin != null)
                {
                    TempData["Message"] = "مدير النظام موجود بالفعل!";
                    TempData["MessageType"] = "warning";
                    return RedirectToAction("Index");
                }

                // إنشاء حساب مدير النظام
                var adminUser = new User
                {
                    FullName = "مدير النظام",
                    Email = "admin@glory77.com",
                    PhoneNumber = "777000000",
                    Role = UserRole.مدير,
                    IsActive = true,
                    IsEmailVerified = true,
                    IsPhoneVerified = true,
                    CreatedAt = DateTime.Now,
                    Address = "مكتب الإدارة الرئيسي",
                    BusinessType = "إدارة النظام",
                    DocumentType = "هوية إدارية",
                    Notes = "حساب مدير النظام الرئيسي - تم إنشاؤه تلقائياً"
                };

                // استخدام UserService لإنشاء المستخدم مع تشفير كلمة المرور
                await _userService.CreateUserAsync(adminUser, "Admin@123456");

                TempData["Message"] = "تم إنشاء حساب مدير النظام بنجاح!";
                TempData["MessageType"] = "success";
                TempData["AdminEmail"] = "admin@glory77.com";
                TempData["AdminPassword"] = "Admin@123456";

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"حدث خطأ أثناء إنشاء مدير النظام: {ex.Message}";
                TempData["MessageType"] = "error";
                return RedirectToAction("Index");
            }
        }

        /// <summary>
        /// التحقق من حالة النظام
        /// </summary>
        [HttpGet]
        public IActionResult CheckSystemStatus()
        {
            var hasAdmin = _context.Users.Any(u => u.Role == UserRole.مدير);
            var userCount = _context.Users.Count();

            var status = new
            {
                HasSystemAdmin = hasAdmin,
                TotalUsers = userCount,
                AdminEmail = hasAdmin ? _context.Users.FirstOrDefault(u => u.Role == UserRole.مدير)?.Email : null
            };

            return Json(status);
        }
    }
}