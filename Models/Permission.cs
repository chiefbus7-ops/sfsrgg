using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("permissions")]
    public class Permission
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("module_id")]
        public int ModuleId { get; set; }

        [Column("action_id")]
        public int? ActionId { get; set; }

        [Required]
        [StringLength(150)]
        [Column("code")]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("name_ar")]
        public string NameAr { get; set; } = string.Empty;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
