using System;

namespace Glory77.Models
{
    public class BalanceRechargeVoucherVm
    {
        public string VoucherType { get; set; }
        public DateTime VoucherDate { get; set; }
        public decimal Amount { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal LocalAmount { get; set; }
        public string Statement { get; set; }
        public string Reference { get; set; }
        public string FromAccount { get; set; }
        public string FromCostCenter { get; set; }
        public string Currency { get; set; }
        public string ToAccount { get; set; }
        public string ClientId { get; set; }
        public decimal ToAmount { get; set; }
        public string ToCostCenter { get; set; }
    }
}