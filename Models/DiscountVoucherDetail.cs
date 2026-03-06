using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("discount_voucher_details")]
    public class DiscountVoucherDetail
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("discount_voucher_id")]
        public int DiscountVoucherId { get; set; }

        [Column("account_id")]
        public int AccountId { get; set; }

        [Column("debit")]
        public decimal Debit { get; set; }

        [Column("credit")]
        public decimal Credit { get; set; }

        [Column("currency")]
        [StringLength(10)]
        public string? Currency { get; set; }

        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [ForeignKey("DiscountVoucherId")]
        public DiscountVoucher DiscountVoucher { get; set; } = null!;
    }
}
