using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("employee_permissions")]
    public class EmployeeModulePermission
    {
        [Key]
        [Column("employee_id")]
        public long EmployeeId { get; set; }

        [Key]
        [Column("module_id")]
        public int ModuleId { get; set; }

        [Key]
        [Column("permission_id")]
        public int PermissionId { get; set; }
    }
}
