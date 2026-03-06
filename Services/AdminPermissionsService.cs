using Inspinia.Models;
using Glory77.Models;
using ASP.Net_Core_MVC.Full.Models;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Inspinia.Services
{
    public class AdminPermissionsService
    {
        private readonly string _adminPermissionsFilePath;

        public AdminPermissionsService()
        {
            _adminPermissionsFilePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "AdminPermissions.json");
        }

        public List<PagePermissionVm> GetAdminPermissions()
        {
            try
            {
                if (!File.Exists(_adminPermissionsFilePath))
                {
                    CreateDefaultAdminPermissions();
                }

                var json = File.ReadAllText(_adminPermissionsFilePath);
                return JsonConvert.DeserializeObject<List<PagePermissionVm>>(json) ?? new List<PagePermissionVm>();
            }
            catch
            {
                return CreateDefaultAdminPermissions();
            }
        }

        public bool HasPermission(string pageKey, string permissionKey)
        {
            var permissions = GetAdminPermissions();
            var page = permissions.FirstOrDefault(p => p.PageKey == pageKey);
            if (page == null) return false;

            var permission = page.Options.FirstOrDefault(o => o.Key == permissionKey);
            return permission?.IsSelected ?? false;
        }

        public bool IsSystemAdmin(UserRole userRole)
        {
            return userRole == UserRole.مدير;
        }

        public List<PagePermissionVm> CreateDefaultAdminPermissions()
        {
            var defaultPermissions = new List<PagePermissionVm>
            {
                new PagePermissionVm
                {
                    PageKey = "dashboard",
                    PageTitle = "لوحة التحكم",
                    Options = new List<PermissionOptionVm>
                    {
                        new PermissionOptionVm { Key = "selectDashboardAll", DisplayName = "تحديد الكل", IsSelected = true },
                        new PermissionOptionVm { Key = "viewDashboard", DisplayName = "مشاهدة", IsSelected = true },
                        new PermissionOptionVm { Key = "manageDashboard", DisplayName = "إدارة", IsSelected = true },
                        new PermissionOptionVm { Key = "configureDashboard", DisplayName = "تكوين", IsSelected = true }
                    }
                },
                new PagePermissionVm
                {
                    PageKey = "users",
                    PageTitle = "إدارة المستخدمين",
                    Options = new List<PermissionOptionVm>
                    {
                        new PermissionOptionVm { Key = "selectUsersAll", DisplayName = "تحديد الكل", IsSelected = true },
                        new PermissionOptionVm { Key = "viewUsers", DisplayName = "مشاهدة", IsSelected = true },
                        new PermissionOptionVm { Key = "addUsers", DisplayName = "إضافة", IsSelected = true },
                        new PermissionOptionVm { Key = "updateUsers", DisplayName = "تحديث", IsSelected = true },
                        new PermissionOptionVm { Key = "deleteUsers", DisplayName = "حذف", IsSelected = true },
                        new PermissionOptionVm { Key = "manageUserRoles", DisplayName = "إدارة الأدوار", IsSelected = true },
                        new PermissionOptionVm { Key = "resetUserPasswords", DisplayName = "إعادة تعيين كلمات المرور", IsSelected = true },
                        new PermissionOptionVm { Key = "activateDeactivateUsers", DisplayName = "تفعيل/إلغاء تفعيل المستخدمين", IsSelected = true }
                    }
                },
                new PagePermissionVm
                {
                    PageKey = "system",
                    PageTitle = "إدارة النظام",
                    Options = new List<PermissionOptionVm>
                    {
                        new PermissionOptionVm { Key = "selectSystemAll", DisplayName = "تحديد الكل", IsSelected = true },
                        new PermissionOptionVm { Key = "viewSystemLogs", DisplayName = "مشاهدة سجلات النظام", IsSelected = true },
                        new PermissionOptionVm { Key = "manageDatabase", DisplayName = "إدارة قاعدة البيانات", IsSelected = true },
                        new PermissionOptionVm { Key = "systemMaintenance", DisplayName = "صيانة النظام", IsSelected = true },
                        new PermissionOptionVm { Key = "securityManagement", DisplayName = "إدارة الأمان", IsSelected = true },
                        new PermissionOptionVm { Key = "backupRestore", DisplayName = "النسخ الاحتياطي والاستعادة", IsSelected = true }
                    }
                }
            };

            SaveAdminPermissions(defaultPermissions);
            return defaultPermissions;
        }

        public void SaveAdminPermissions(List<PagePermissionVm> permissions)
        {
            try
            {
                var directory = Path.GetDirectoryName(_adminPermissionsFilePath);
                if (!Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                var json = JsonConvert.SerializeObject(permissions, Formatting.Indented);
                File.WriteAllText(_adminPermissionsFilePath, json);
            }
            catch
            {
                // Handle error silently for now
            }
        }

        public bool ValidateAdminAccess(User user)
        {
            if (user == null) return false;
            
            // Check if user is system admin
            if (!IsSystemAdmin(user.Role)) return false;
            
            // Check if user is active
            if (!user.IsActive) return false;
            
            return true;
        }

        public List<string> GetAdminCapabilities()
        {
            return new List<string>
            {
                "إدارة جميع المستخدمين",
                "إدارة الصلاحيات",
                "إدارة النظام",
                "الوصول لجميع التقارير",
                "إدارة قاعدة البيانات",
                "النسخ الاحتياطي والاستعادة",
                "إدارة الأمان",
                "تكوين النظام"
            };
        }
    }
}