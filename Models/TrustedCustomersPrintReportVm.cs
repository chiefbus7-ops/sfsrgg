using System;
using System.Collections.Generic;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class TrustedCustomersPrintReportVm
    {
        public DateTime PrintedAt { get; set; }
        public TrustedCustomersFilterDto Filters { get; set; }
        public List<TrustedCustomerRowVm> Rows { get; set; }
    }

    public class TrustedCustomersFilterDto
    {
        public string Date { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Store { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Status { get; set; }
        public int? Limit { get; set; }
    }
}
