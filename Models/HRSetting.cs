using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inspinia.Models
{
    [Table("hr_settings")]
    public class HRSetting
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("setting_key")]
        public string SettingKey { get; set; }

        [StringLength(200)]
        [Column("setting_name")]
        public string SettingName { get; set; }

        [Column("setting_value")]
        public string SettingValue { get; set; }

        [StringLength(50)]
        [Column("setting_type")]
        public string SettingType { get; set; } = "text";

        [Column("description")]
        public string Description { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [StringLength(100)]
        [Column("created_by")]
        public string CreatedBy { get; set; }
    }
}
