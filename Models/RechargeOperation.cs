using System;

namespace Glory77.Models
{
    public class RechargeOperation
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string ServiceType { get; set; } = string.Empty;
        public string ReferenceNumber { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal Commission { get; set; }
        public decimal NetAmount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int UserId { get; set; }
        public Customer? Customer { get; set; }
        public User? User { get; set; }
    }
}