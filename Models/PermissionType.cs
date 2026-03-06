using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("permissions")]
    public class PermissionType
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("key")]
        public string Key { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("name_ar")]
        public string NameAr { get; set; } = string.Empty;
    }
}
