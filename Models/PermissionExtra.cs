using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("permission_extras")]
    public class PermissionExtra
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("permission_id")]
        public int PermissionId { get; set; }

        [StringLength(150)]
        [Column("code")]
        public string? Code { get; set; }

        [StringLength(255)]
        [Column("name_ar")]
        public string? NameAr { get; set; }
    }
}
