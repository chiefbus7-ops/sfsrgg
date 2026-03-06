using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("discount_vouchers")]
    public class DiscountVoucher
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("voucher_number")]
        [Required]
        [StringLength(50)]
        public string VoucherNumber { get; set; } = string.Empty;

        [Column("voucher_date")]
        public DateTime VoucherDate { get; set; } = DateTime.UtcNow;

        [Column("voucher_type")]
        [StringLength(50)]
        public string VoucherType { get; set; } = "سند تسوية";

        [Column("sequence")]
        public int Sequence { get; set; }

        [Column("account")]
        [StringLength(150)]
        public string? Account { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("reference")]
        [StringLength(100)]
        public string? Reference { get; set; }

        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [Column("created_by")]
        [StringLength(100)]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<DiscountVoucherDetail> Details { get; set; } = new List<DiscountVoucherDetail>();
    }
}
