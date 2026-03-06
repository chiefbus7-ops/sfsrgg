using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("accounting_entries")]
    public class AccountingEntry
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("number")]
        [StringLength(50)]
        public string Number { get; set; } = string.Empty;

        [Column("date")]
        public DateTime Date { get; set; } = DateTime.Now;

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

        [Column("from_currency")]
        [StringLength(50)]
        public string? FromCurrency { get; set; }

        [Column("to_currency")]
        [StringLength(50)]
        public string? ToCurrency { get; set; }

        [Column("fx_rate")]
        public decimal? FxRate { get; set; }

        [Column("fx_equivalent")]
        public decimal? FxEquivalent { get; set; }

        [Column("amount_in_words")]
        [StringLength(1000)]
        public string? AmountInWords { get; set; }

        [Column("reference")]
        [StringLength(150)]
        public string? Reference { get; set; }

        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
