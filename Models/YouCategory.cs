using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("you_categories")]
    public class YouCategory
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("category")]
        public string Category { get; set; } = string.Empty;

        [Required]
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Required]
        [Column("binding_amount", TypeName = "decimal(18,2)")]
        public decimal BindingAmount { get; set; }

        [MaxLength(100)]
        [Column("provider_binding_number")]
        public string? ProviderBindingNumber { get; set; }

        [Required]
        [Column("robot_flag")]
        public int RobotFlag { get; set; } = 0; // 0 or 1

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("unit_price", TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column("excluded_providers")]
        public string? ExcludedProviders { get; set; } // JSON array of provider IDs

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [MaxLength(100)]
        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [MaxLength(100)]
        [Column("updated_by")]
        public string? UpdatedBy { get; set; }
    }
}
