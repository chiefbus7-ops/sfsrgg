using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("currency_exchanges")]
    public class CurrencyExchange
    {
        public int Id { get; set; }

        public string ReferenceType { get; set; } // e.g., "InsuranceAmount"
        
        public int? ReferenceId { get; set; }

        [Required]
        public int FromCurrencyId { get; set; }
        [ForeignKey("FromCurrencyId")]
        public virtual Currency FromCurrency { get; set; }

        [Required]
        public int ToCurrencyId { get; set; }
        [ForeignKey("ToCurrencyId")]
        public virtual Currency ToCurrency { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ForeignAmount { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal ExchangeRate { get; set; }

        [Required]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal LocalAmount { get; set; }

        public int? ExchangeAccountId { get; set; } // حساب صندوق المصارفة
        [ForeignKey("ExchangeAccountId")]
        public virtual Account ExchangeAccount { get; set; }

        public DateTime ExchangeDate { get; set; }

        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
