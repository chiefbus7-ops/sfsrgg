using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using ASP.Net_Core_MVC.Full.Models;

namespace Inspinia.Services
{
    /// <summary>
    /// خدمة إدارة الصلاحيات - تحميل البيانات من ملف JSON بدلاً من الكود المباشر
    /// </summary>
    public class PermissionsService
    {
        private readonly string _dataPath;
        private List<PermissionCategoryVm> _cachedPermissions = new List<PermissionCategoryVm>();

        public PermissionsService()
        {
            _dataPath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "PermissionsData.json");
        }

        /// <summary>
        /// تحميل جميع الصلاحيات من ملف JSON
        /// </summary>
        /// <returns>قائمة الصلاحيات</returns>
        public List<PermissionCategoryVm> GetAllPermissions()
        {
            if (_cachedPermissions != null && _cachedPermissions.Count > 0)
                return _cachedPermissions;

            try
            {
                if (!File.Exists(_dataPath))
                {
                    // إنشاء ملف افتراضي إذا لم يكن موجوداً
                    CreateDefaultPermissionsFile();
                }

                var jsonContent = File.ReadAllText(_dataPath);
                var categoriesData = JsonSerializer.Deserialize<List<PermissionCategoryData>>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                });

                _cachedPermissions = ConvertToPermissionCategoryVm(categoriesData);
                return _cachedPermissions;
            }
            catch (Exception ex)
            {
                // في حالة الخطأ، إرجاع قائمة افتراضية
                Console.WriteLine($"خطأ في تحميل الصلاحيات: {ex.Message}");
                return GetDefaultPermissions();
            }
        }

        /// <summary>
        /// تحويل بيانات JSON إلى نموذج PermissionCategoryVm
        /// </summary>
        private List<PermissionCategoryVm> ConvertToPermissionCategoryVm(List<PermissionCategoryData> categoriesData)
        {
            var result = new List<PermissionCategoryVm>();

            foreach (var categoryData in categoriesData)
            {
                var pages = new List<PagePermissionVm>();
                foreach (var pageData in categoryData.Pages)
                {
                    var options = new List<PermissionOptionVm>();
                    foreach (var option in pageData.Options)
                    {
                        options.Add(new PermissionOptionVm
                        {
                            Key = option.Key,
                            DisplayName = option.DisplayName,
                            IsSelected = option.IsSelected
                        });
                    }

                    pages.Add(new PagePermissionVm
                    {
                        PageKey = pageData.PageKey,
                        PageTitle = pageData.PageTitle,
                        Options = options
                    });
                }

                result.Add(new PermissionCategoryVm
                {
                    Category = categoryData.Category,
                    Pages = pages
                });
            }

            return result;
        }

        /// <summary>
        /// إنشاء ملف صلاحيات افتراضي
        /// </summary>
        private void CreateDefaultPermissionsFile()
        {
            var defaultPermissions = GetDefaultPermissionsData();
            var jsonContent = JsonSerializer.Serialize(defaultPermissions, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });

            Directory.CreateDirectory(Path.GetDirectoryName(_dataPath));
            File.WriteAllText(_dataPath, jsonContent);
        }

        /// <summary>
        /// الحصول على صلاحيات افتراضية في حالة الخطأ
        /// </summary>
        private List<PermissionCategoryVm> GetDefaultPermissions()
        {
            return new List<PermissionCategoryVm>
            {
                new PermissionCategoryVm
                {
                    Category = "إدارة النظام",
                    Pages = new List<PagePermissionVm>
                    {
                        new PagePermissionVm
                        {
                            PageKey = "employees",
                            PageTitle = "الموظفين",
                            Options = new List<PermissionOptionVm>
                            {
                                new PermissionOptionVm { Key = "selectEmployeesAll", DisplayName = "تحديد الكل", IsSelected = true },
                                new PermissionOptionVm { Key = "viewEmployees", DisplayName = "مشاهدة", IsSelected = true },
                                new PermissionOptionVm { Key = "addEmployees", DisplayName = "اضافة", IsSelected = true },
                                new PermissionOptionVm { Key = "updateEmployees", DisplayName = "تحديث", IsSelected = false },
                                new PermissionOptionVm { Key = "deleteEmployees", DisplayName = "حذف", IsSelected = false },
                                new PermissionOptionVm { Key = "defineEmployeesPrintFields", DisplayName = "تحديد الحقول للطباعه", IsSelected = false }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// بيانات الصلاحيات الافتراضية للإنشاء
        /// </summary>
        private List<PermissionCategoryData> GetDefaultPermissionsData()
        {
            return new List<PermissionCategoryData>
            {
                new PermissionCategoryData
                {
                    Category = "إدارة النظام",
                    Pages = new List<PagePermissionData>
                    {
                        new PagePermissionData
                        {
                            PageKey = "employees",
                            PageTitle = "الموظفين",
                            Options = new List<PermissionOptionData>
                            {
                                new PermissionOptionData { Key = "selectEmployeesAll", DisplayName = "تحديد الكل", IsSelected = true },
                                new PermissionOptionData { Key = "viewEmployees", DisplayName = "مشاهدة", IsSelected = true },
                                new PermissionOptionData { Key = "addEmployees", DisplayName = "اضافة", IsSelected = true },
                                new PermissionOptionData { Key = "updateEmployees", DisplayName = "تحديث", IsSelected = false },
                                new PermissionOptionData { Key = "deleteEmployees", DisplayName = "حذف", IsSelected = false },
                                new PermissionOptionData { Key = "defineEmployeesPrintFields", DisplayName = "تحديد الحقول للطباعه", IsSelected = false }
                            }
                        }
                    }
                }
            };
        }

        /// <summary>
        /// حفظ الصلاحيات المحدثة
        /// </summary>
        public void SavePermissions(List<PermissionCategoryVm> permissions)
        {
            try
            {
                var categoriesData = new List<PermissionCategoryData>();
                
                foreach (var category in permissions)
                {
                    var pagesData = new List<PagePermissionData>();
                    foreach (var page in category.Pages)
                    {
                        var options = new List<PermissionOptionData>();
                        foreach (var option in page.Options)
                        {
                            options.Add(new PermissionOptionData
                            {
                                Key = option.Key,
                                DisplayName = option.DisplayName,
                                IsSelected = option.IsSelected
                            });
                        }

                        pagesData.Add(new PagePermissionData
                        {
                            PageKey = page.PageKey,
                            PageTitle = page.PageTitle,
                            Options = options
                        });
                    }

                    categoriesData.Add(new PermissionCategoryData
                    {
                        Category = category.Category,
                        Pages = pagesData
                    });
                }

                var jsonContent = JsonSerializer.Serialize(categoriesData, new JsonSerializerOptions
                {
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    WriteIndented = true,
                    Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
                });

                File.WriteAllText(_dataPath, jsonContent);
                _cachedPermissions = null; // إعادة تعيين الكاش
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"فشل في حفظ الصلاحيات: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// إعادة تحميل الصلاحيات من الملف
        /// </summary>
        public void RefreshPermissions()
        {
            _cachedPermissions = null;
        }
    }

    /// <summary>
    /// نموذج بيانات تصنيف الصلاحيات للـ JSON
    /// </summary>
    public class PermissionCategoryData
    {
        public string Category { get; set; } = string.Empty;
        public List<PagePermissionData> Pages { get; set; } = new List<PagePermissionData>();
    }

    /// <summary>
    /// نموذج بيانات الصفحة للـ JSON
    /// </summary>
    public class PagePermissionData
    {
        public string PageKey { get; set; } = string.Empty;
        public string PageTitle { get; set; } = string.Empty;
        public List<PermissionOptionData> Options { get; set; } = new List<PermissionOptionData>();
    }

    /// <summary>
    /// نموذج بيانات الصلاحية للـ JSON
    /// </summary>
    public class PermissionData
    {
        public string PageKey { get; set; } = string.Empty;
        public string PageTitle { get; set; } = string.Empty;
        public List<PermissionOptionData> Options { get; set; } = new List<PermissionOptionData>();
    }

    /// <summary>
    /// نموذج بيانات خيار الصلاحية للـ JSON
    /// </summary>
    public class PermissionOptionData
    {
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public bool IsSelected { get; set; }
    }
}