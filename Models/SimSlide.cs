using System;
using System.ComponentModel.DataAnnotations;

namespace Inspinia.Models
{
    public class SimSlide
    {
        public int Id { get; set; }
        
        [MaxLength(50)]
        public string SlideNumber { get; set; }
        
        public decimal? Balance { get; set; }
        
        public int? Location { get; set; }
        
        [MaxLength(100)]
        public string Password { get; set; }
        
        [MaxLength(100)]
        public string Network { get; set; }
        
        [MaxLength(200)]
        public string Device { get; set; }
        
        public int? EmployeeId { get; set; }
        
        [MaxLength(200)]
        public string EmployeeName { get; set; }
        
        [MaxLength(100)]
        public string AccountNumber { get; set; }
        
        [MaxLength(200)]
        public string AccountName { get; set; }
        
        public decimal? MinAmount { get; set; }
        
        public int? TwoFactorSeconds { get; set; }
        
        [MaxLength(200)]
        public string BalanceQueryCode { get; set; }
        
        public decimal? MinAutoFeedBalance { get; set; }
        
        public bool? IsWorking { get; set; }
        
        [MaxLength(300)]
        public string PaymentDialCode { get; set; }
        
        [MaxLength(20)]
        public string ContactType { get; set; } // ussd | sms
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
