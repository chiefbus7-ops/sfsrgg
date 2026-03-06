using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("exchange_rates")]
    public class ExchangeRate
    {
        public int Id { get; set; }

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
        public decimal Rate { get; set; }

        [Required]
        public DateTime RateDate { get; set; }

        public string Source { get; set; } = "يدوي"; // يدوي / بنك / سوق

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
