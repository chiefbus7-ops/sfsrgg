using System;
namespace Glory77.Models
{
    public class DebitNoticeViewModel
    {
        public string NoticeNumber { get; set; } = "";
        public DateTime Date { get; set; }
        public string CustomerName { get; set; } = "";
        public string AccountNumber { get; set; } = "";
        public string Currency { get; set; } = "";
        public decimal Amount { get; set; }
        public string ServiceCode { get; set; } = "";
        public string AmountInWords { get; set; } = "";
        public string TotalText { get; set; } = "";
        public string Statement { get; set; } = "";
        public string EmployeeCode { get; set; } = "";
        public string PrintTime { get; set; } = "";
    }
}
