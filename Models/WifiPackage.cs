using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("wifi_packages")]
    public class WifiPackage
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("package_name")]
        public string PackageName { get; set; } = string.Empty;

        [Required]
        [Column("price", TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        [Column("category_id")]
        public int? CategoryId { get; set; }

        [Column("connection_id")]
        public int? ConnectionId { get; set; }

        [MaxLength(100)]
        [Column("unified_code")]
        public string? UnifiedCode { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("call_code")]
        public string CallCode { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("internet")]
        public string? Internet { get; set; }

        [MaxLength(100)]
        [Column("sms")]
        public string? Sms { get; set; }

        [MaxLength(100)]
        [Column("calls")]
        public string? Calls { get; set; }

        [MaxLength(500)]
        [Column("description")]
        public string? Description { get; set; }

        [Required]
        [Column("provider_amount_6", TypeName = "decimal(18,2)")]
        public decimal ProviderAmount6 { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("provider_binding_6")]
        public string ProviderBinding6 { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("provider_binding_7")]
        public string ProviderBinding7 { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("provider_binding_f")]
        public string ProviderBindingF { get; set; } = string.Empty;

        [Required]
        [MaxLength(200)]
        [Column("package_name_f")]
        public string PackageNameF { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("provider_binding_8")]
        public string ProviderBinding8 { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("main_category")]
        public string? MainCategory { get; set; }

        [Required]
        [Column("convert_to_robot")]
        public int ConvertToRobot { get; set; } = 0; // 0 or 1

        [Column("price_increase")]
        public int PriceIncrease { get; set; } = 0; // 0 or 1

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

        // Navigation property
        [ForeignKey("CategoryId")]
        public YouCategory? Category { get; set; }
    }
}
