using System;

namespace Glory77.Models
{
    public class RechargeVoucherPrintRow
    {
        public int Id { get; set; }
        public string VoucherNumber { get; set; } = "";
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "";
        public string FromAccount { get; set; } = "";
        public string ToAccount { get; set; } = "";
        public string Statement { get; set; } = "";
        public DateTime VoucherDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";
    }
}
