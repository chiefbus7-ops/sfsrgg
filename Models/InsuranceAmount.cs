using System;
using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class InsuranceAmount
    {
        public int Id { get; set; }
        
        [Required]
        public string Customer { get; set; }
        
        [Required]
        public string InsuranceType { get; set; }
        
        [Required]
        public decimal Amount { get; set; }
        
        [Required]
        public DateTimeOffset StartDate { get; set; }
        
        [Required]
        public DateTimeOffset EndDate { get; set; }
        
        public int CurrencyId { get; set; }
        public virtual Currency Currency { get; set; }

        public int? ExchangeId { get; set; }
        public virtual CurrencyExchange? Exchange { get; set; }

        [Required]
        public string Status { get; set; }
        
        public int? BoxAccountId { get; set; }

        public string Statement { get; set; }

        public virtual Account? BoxAccount { get; set; }

        public DateTimeOffset CreatedAt { get; set; }
        
        public string CreatedBy { get; set; }
    }
}
