using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.Net_Core_MVC.Full.Models
{
    /// <summary>
    /// نموذج الصفحة (Page)
    /// </summary>
    [Table("Pages")]
    public class Page
    {
        [Key]
        public int PageId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string PageKey { get; set; }
        
        [Required]
        [StringLength(200)]
        public string PageTitle { get; set; }
        
        // Navigation property
        public virtual ICollection<Permission> Permissions { get; set; } = new List<Permission>();
    }

    /// <summary>
    /// نموذج الصلاحية (Permission)
    /// </summary>
    [Table("Permissions")]
    public class Permission
    {
        [Key]
        public int PermissionId { get; set; }
        
        [Required]
        public int PageId { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Key { get; set; }
        
        [Required]
        [StringLength(200)]
        public string DisplayName { get; set; }
        
        // Navigation properties
        [ForeignKey("PageId")]
        public virtual Page Page { get; set; }
        
        public virtual ICollection<EmployeePermission> EmployeePermissions { get; set; } = new List<EmployeePermission>();
    }

    /// <summary>
    /// نموذج صلاحيات الموظف (EmployeePermission)
    /// </summary>
    [Table("EmployeePermissions")]
    public class EmployeePermission
    {
        [Key]
        public int EmployeePermissionId { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public int PermissionId { get; set; }
        
        public bool IsSelected { get; set; }
        
        // Navigation properties
        [ForeignKey("PermissionId")]
        public virtual Permission Permission { get; set; }
    }
}