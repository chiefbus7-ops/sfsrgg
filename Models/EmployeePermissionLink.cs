using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("employee_permissions")]
    public class EmployeePermissionLink
    {
        [Key]
        [Column("employee_id")]
        public long EmployeeId { get; set; }

        [Key]
        [Column("permission_id")]
        public int PermissionId { get; set; }

        [Column("granted_at")]
        public DateTime GrantedAt { get; set; } = DateTime.UtcNow;
    }
}
