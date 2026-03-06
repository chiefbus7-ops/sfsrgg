using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("service_categories")]
    public class ServiceCategory
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("name")]
        public string Name { get; set; } = null!;

        [Required]
        [MaxLength(100)]
        [Column("network")]
        public string Network { get; set; } = null!;

        [Required]
        [MaxLength(20)]
        [Column("display_type")]
        public string DisplayType { get; set; } = "icon";

        [Column("image_path")]
        public string? ImagePath { get; set; }

        [MaxLength(120)]
        [Column("icon_class")]
        public string? IconClass { get; set; }

        [MaxLength(20)]
        [Column("icon_color")]
        public string IconColor { get; set; } = "#000000";

        [MaxLength(20)]
        [Column("icon_bg_color")]
        public string IconBgColor { get; set; } = "#000000";

        [MaxLength(20)]
        [Column("text_color")]
        public string TextColor { get; set; } = "#000000";

        [MaxLength(20)]
        [Column("text_bg_color")]
        public string TextBgColor { get; set; } = "#000000";

        [Column("game_notes")]
        public string? GameNotes { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        [Column("updated_at")]
        public DateTimeOffset UpdatedAt { get; set; } = DateTimeOffset.UtcNow;

        public List<ServiceCategoryService> CategoryServices { get; set; } = new();
        public List<ServiceCategoryGame> CategoryGames { get; set; } = new();
    }
}
