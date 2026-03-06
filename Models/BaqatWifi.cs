using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    /// <summary>
    /// بيانات باقات واي - تستخدمها صفحة BaqatWai و API BaqatWifi فقط (لا تستخدم WifiPackage).
    /// </summary>
    [Table("baqat_wifi")]
    public class BaqatWifi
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

        [MaxLength(100)]
        [Column("unified_code")]
        public string? UnifiedCode { get; set; }

        [Required]
        [MaxLength(200)]
        [Column("call_code")]
        public string CallCode { get; set; } = string.Empty;

        [Required]
        [Column("quantity")]
        public int Quantity { get; set; }

        [Required]
        [Column("unit_price", TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [MaxLength(100)]
        [Column("sms")]
        public string? Sms { get; set; }

        [MaxLength(100)]
        [Column("calls")]
        public string? Calls { get; set; }

        [MaxLength(100)]
        [Column("internet")]
        public string? Internet { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
