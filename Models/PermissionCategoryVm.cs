using System;
using System.Collections.Generic;

namespace ASP.Net_Core_MVC.Full.Models
{
    /// <summary>
    /// نموذج لتصنيف الصلاحيات
    /// </summary>
    public class PermissionCategoryVm
    {
        public string Category { get; set; } = string.Empty;
        public List<PagePermissionVm> Pages { get; set; } = new List<PagePermissionVm>();
    }
}