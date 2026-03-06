using System;
using System.Collections.Generic;
using System.Linq;
using ASP.Net_Core_MVC.Full.Models;

namespace Inspinia.Services
{
    /// <summary>
    /// خدمة إدارة الصلاحيات من قاعدة البيانات
    /// </summary>
    public class DatabasePermissionsService
    {
        // For demo purposes, we'll use in-memory data
        // In a real application, this would connect to a database
        private static List<Page> _pages = new List<Page>();
        private static List<Permission> _permissions = new List<Permission>();
        private static List<EmployeePermission> _employeePermissions = new List<EmployeePermission>();
        
        static DatabasePermissionsService()
        {
            // Initialize with sample data
            InitializeSampleData();
        }
        
        /// <summary>
        /// تهيئة البيانات التجريبية
        /// </summary>
        private static void InitializeSampleData()
        {
            // Create sample pages
            var pages = new List<Page>
            {
                new Page { PageId = 1, PageKey = "employees", PageTitle = "الموظفين" },
                new Page { PageId = 2, PageKey = "customers", PageTitle = "العملاء" },
                new Page { PageId = 3, PageKey = "devices", PageTitle = "الأجهزة" },
                new Page { PageId = 4, PageKey = "services", PageTitle = "الخدمات" },
                new Page { PageId = 5, PageKey = "reports", PageTitle = "التقارير" },
                new Page { PageId = 6, PageKey = "settings", PageTitle = "الإعدادات" }
            };
            
            _pages.AddRange(pages);
            
            // Create sample permissions
            var permissions = new List<Permission>
            {
                // Employee permissions
                new Permission { PermissionId = 1, PageId = 1, Key = "selectEmployeesAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 2, PageId = 1, Key = "viewEmployees", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 3, PageId = 1, Key = "addEmployees", DisplayName = "اضافة" },
                new Permission { PermissionId = 4, PageId = 1, Key = "updateEmployees", DisplayName = "تحديث" },
                new Permission { PermissionId = 5, PageId = 1, Key = "deleteEmployees", DisplayName = "حذف" },
                new Permission { PermissionId = 6, PageId = 1, Key = "defineEmployeesPrintFields", DisplayName = "تحديد الحقول للطباعه" },
                
                // Customer permissions
                new Permission { PermissionId = 7, PageId = 2, Key = "selectCustomersAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 8, PageId = 2, Key = "viewCustomers", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 9, PageId = 2, Key = "addCustomers", DisplayName = "اضافة" },
                new Permission { PermissionId = 10, PageId = 2, Key = "updateCustomers", DisplayName = "تحديث" },
                new Permission { PermissionId = 11, PageId = 2, Key = "deleteCustomers", DisplayName = "حذف" },
                new Permission { PermissionId = 12, PageId = 2, Key = "defineCustomersPrintFields", DisplayName = "تحديد الحقول للطباعه" },
                
                // Device permissions
                new Permission { PermissionId = 13, PageId = 3, Key = "selectDevicesAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 14, PageId = 3, Key = "viewDevices", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 15, PageId = 3, Key = "addDevices", DisplayName = "اضافة" },
                new Permission { PermissionId = 16, PageId = 3, Key = "updateDevices", DisplayName = "تحديث" },
                new Permission { PermissionId = 17, PageId = 3, Key = "deleteDevices", DisplayName = "حذف" },
                new Permission { PermissionId = 18, PageId = 3, Key = "defineDevicesPrintFields", DisplayName = "تحديد الحقول للطباعه" },
                
                // Service permissions
                new Permission { PermissionId = 19, PageId = 4, Key = "selectServicesAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 20, PageId = 4, Key = "viewServices", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 21, PageId = 4, Key = "addServices", DisplayName = "اضافة" },
                new Permission { PermissionId = 22, PageId = 4, Key = "updateServices", DisplayName = "تحديث" },
                new Permission { PermissionId = 23, PageId = 4, Key = "deleteServices", DisplayName = "حذف" },
                new Permission { PermissionId = 24, PageId = 4, Key = "defineServicesPrintFields", DisplayName = "تحديد الحقول للطباعه" },
                
                // Report permissions
                new Permission { PermissionId = 25, PageId = 5, Key = "selectReportsAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 26, PageId = 5, Key = "viewReports", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 27, PageId = 5, Key = "generateReports", DisplayName = "إنشاء التقارير" },
                new Permission { PermissionId = 28, PageId = 5, Key = "exportReports", DisplayName = "تصدير" },
                new Permission { PermissionId = 29, PageId = 5, Key = "deleteReports", DisplayName = "حذف" },
                
                // Settings permissions
                new Permission { PermissionId = 30, PageId = 6, Key = "selectSettingsAll", DisplayName = "تحديد الكل" },
                new Permission { PermissionId = 31, PageId = 6, Key = "viewSettings", DisplayName = "مشاهدة" },
                new Permission { PermissionId = 32, PageId = 6, Key = "updateSettings", DisplayName = "تحديث" },
                new Permission { PermissionId = 33, PageId = 6, Key = "backupSettings", DisplayName = "نسخ احتياطي" },
                new Permission { PermissionId = 34, PageId = 6, Key = "restoreSettings", DisplayName = "استعادة" }
            };
            
            _permissions.AddRange(permissions);
        }
        
        /// <summary>
        /// الحصول على جميع الصفحات
        /// </summary>
        public List<Page> GetAllPages()
        {
            return _pages;
        }
        
        /// <summary>
        /// الحصول على جميع الصلاحيات
        /// </summary>
        public List<Permission> GetAllPermissions()
        {
            return _permissions;
        }
        
        /// <summary>
        /// الحصول على صلاحيات موظف محدد
        /// </summary>
        public List<EmployeePermission> GetEmployeePermissions(int employeeId)
        {
            return _employeePermissions.Where(ep => ep.EmployeeId == employeeId).ToList();
        }
        
        /// <summary>
        /// تحديث صلاحيات موظف
        /// </summary>
        public void UpdateEmployeePermissions(int employeeId, List<int> permissionIds)
        {
            // Remove existing permissions for this employee
            _employeePermissions.RemoveAll(ep => ep.EmployeeId == employeeId);
            
            // Add new permissions
            foreach (var permissionId in permissionIds)
            {
                _employeePermissions.Add(new EmployeePermission
                {
                    EmployeeId = employeeId,
                    PermissionId = permissionId,
                    IsSelected = true
                });
            }
        }
        
        /// <summary>
        /// التحقق من صلاحية موظف
        /// </summary>
        public bool HasPermission(int employeeId, string permissionKey)
        {
            var permission = _permissions.FirstOrDefault(p => p.Key == permissionKey);
            if (permission == null) return false;
            
            return _employeePermissions.Any(ep => 
                ep.EmployeeId == employeeId && 
                ep.PermissionId == permission.PermissionId && 
                ep.IsSelected);
        }
        
        /// <summary>
        /// الحصول على صلاحيات مرتبطة بصفحة معينة
        /// </summary>
        public List<Permission> GetPermissionsByPage(int pageId)
        {
            return _permissions.Where(p => p.PageId == pageId).ToList();
        }
        
        /// <summary>
        /// الحصول على صلاحيات مرتبطة بمفتاح صفحة معين
        /// </summary>
        public List<Permission> GetPermissionsByPageKey(string pageKey)
        {
            var page = _pages.FirstOrDefault(p => p.PageKey == pageKey);
            if (page == null) return new List<Permission>();
            
            return GetPermissionsByPage(page.PageId);
        }
    }
}