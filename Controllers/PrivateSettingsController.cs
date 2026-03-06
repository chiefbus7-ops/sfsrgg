using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Glory77.Models;
using Glory77.Data;
using Microsoft.EntityFrameworkCore;

namespace Inspinia.Controllers
{
    public class PrivateSettingsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PrivateSettingsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Get the current user's private settings or create new ones if none exist
            var userId = GetCurrentUserId(); // This would be implemented based on your auth system
            var privateSettings = _context.PrivateSettings.FirstOrDefault(s => s.UserId == userId) ?? new PrivateSetting { UserId = userId };

            var vm = new PrivateSettingsIndexVm
            {
                PrivateSetting = privateSettings,
                TreeData = new List<object>
                {
                    new { 
                        id = "1", 
                        parent = "#", 
                        text = "الإعدادات الخاصة", 
                        icon = "ti ti-user fs-lg text-primary",
                        state = new { opened = true }
                    },
                    new { 
                        id = "2", 
                        parent = "1", 
                        text = "الملف الشخصي", 
                        icon = "ti ti-user-circle fs-lg text-success"
                    },
                    new { 
                        id = "3", 
                        parent = "1", 
                        text = "الإعدادات الأمنية", 
                        icon = "ti ti-shield fs-lg text-warning"
                    },
                    new { 
                        id = "4", 
                        parent = "1", 
                        text = "التفضيلات", 
                        icon = "ti ti-settings fs-lg text-info"
                    }
                }
            };

            return View(vm);
        }

        [HttpGet]
        public IActionResult GetPrivateSetting(int id)
        {
            var userId = GetCurrentUserId();
            var setting = _context.PrivateSettings.FirstOrDefault(s => s.Id == id && s.UserId == userId);
            if (setting == null)
            {
                return Json(new { success = false, message = "الإعدادات غير موجودة" });
            }

            return Json(new { success = true, data = setting });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SavePrivateSettings(PrivateSetting model)
        {
            var userId = GetCurrentUserId();
            
            if (ModelState.IsValid)
            {
                if (model.Id == 0)
                {
                    // New setting
                    model.UserId = userId;
                    model.CreatedAt = DateTime.Now;
                    _context.PrivateSettings.Add(model);
                }
                else
                {
                    // Update existing setting
                    var existingSetting = _context.PrivateSettings.FirstOrDefault(s => s.Id == model.Id && s.UserId == userId);
                    if (existingSetting != null)
                    {
                        // Update properties
                        existingSetting.Theme = model.Theme;
                        existingSetting.Language = model.Language;
                        existingSetting.EmailNotifications = model.EmailNotifications;
                        existingSetting.SmsNotifications = model.SmsNotifications;
                        existingSetting.TwoFactorAuth = model.TwoFactorAuth;
                        existingSetting.ProfileVisibility = model.ProfileVisibility;
                        existingSetting.DefaultDashboardView = model.DefaultDashboardView;
                        existingSetting.TimeZone = model.TimeZone;
                        existingSetting.DateFormat = model.DateFormat;
                        existingSetting.UpdatedAt = DateTime.Now;
                    }
                }

                _context.SaveChanges();
                return Json(new { success = true, message = "تم حفظ الإعدادات بنجاح" });
            }

            return Json(new { success = false, message = "حدث خطأ في التحقق من البيانات" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateSetting(string key, string value)
        {
            try
            {
                var userId = GetCurrentUserId();
                var setting = _context.PrivateSettings.FirstOrDefault(s => s.UserId == userId);
                
                if (setting == null)
                {
                    // Create new setting if it doesn't exist
                    setting = new PrivateSetting { UserId = userId };
                    _context.PrivateSettings.Add(setting);
                }

                // Update the specific setting based on the key
                switch (key)
                {
                    case "theme":
                        setting.Theme = value;
                        break;
                    case "language":
                        // Convert Arabic/English to language codes
                        setting.Language = value == "الإنجليزية" ? "en" : "ar";
                        break;
                    case "timezone":
                        setting.TimeZone = value;
                        break;
                    case "dateformat":
                        setting.DateFormat = value;
                        break;
                    case "2fa":
                        setting.TwoFactorAuth = value == "مفعل";
                        break;
                    case "privacy":
                        // Convert visibility text to codes
                        if (value == "عام") setting.ProfileVisibility = "public";
                        else if (value == "الأصدقاء فقط") setting.ProfileVisibility = "friends";
                        else if (value == "خاص") setting.ProfileVisibility = "private";
                        else setting.ProfileVisibility = "public";
                        break;
                    case "email":
                        setting.EmailNotifications = value == "مفعل";
                        break;
                    case "sms":
                        setting.SmsNotifications = value == "مفعل";
                        break;
                    case "view":
                        // Convert dashboard view text to codes
                        if (value == "ملخص") setting.DefaultDashboardView = "summary";
                        else if (value == "مفصل") setting.DefaultDashboardView = "detailed";
                        else if (value == "مخصص") setting.DefaultDashboardView = "custom";
                        else setting.DefaultDashboardView = "summary";
                        break;
                    default:
                        return Json(new { success = false, message = "إعداد غير معروف" });
                }

                setting.UpdatedAt = DateTime.Now;
                _context.SaveChanges();

                return Json(new { success = true, message = "تم تحديث الإعداد بنجاح" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "حدث خطأ أثناء تحديث الإعداد: " + ex.Message });
            }
        }

        // This method would be implemented based on your authentication system
        private int GetCurrentUserId()
        {
            // For now, returning a default user ID
            // In a real implementation, this would get the current user's ID from the authentication system
            return 1;
        }
    }
}