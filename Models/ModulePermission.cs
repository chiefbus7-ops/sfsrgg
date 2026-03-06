using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("module_permissions")]
    public class ModulePermission
    {
        [Key]
        [Column("module_id")]
        public int ModuleId { get; set; }

        [Key]
        [Column("permission_id")]
        public int PermissionId { get; set; }
    }
}
