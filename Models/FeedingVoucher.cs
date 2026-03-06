using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    /// <summary>
    /// يمثل كيان سند تغذية الرصيد في قاعدة البيانات
    /// </summary>
    [Table("feeding_vouchers")]
    public class FeedingVoucher
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("number")]
        [Required]
        [StringLength(50)]
        public string Number { get; set; } = string.Empty;

        [Column("date")]        
        public DateTimeOffset Date { get; set; } = DateTimeOffset.UtcNow;

        [Column("type")]
        [StringLength(100)]
        public string? Type { get; set; }

        [Column("status")]
        [StringLength(100)]
        public string? Status { get; set; }

        [Column("account")]
        [StringLength(150)]
        public string? Account { get; set; }

        [Column("cost_center")]
        [StringLength(150)]
        public string? CostCenter { get; set; }

        [Column("amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Column("reference")]
        [StringLength(150)]
        public string? Reference { get; set; }

        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [Column("created_at")]
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
        
        [Column("created_by")]
        [StringLength(100)]
        public string? CreatedBy { get; set; }
    }
}