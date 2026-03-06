using System;
using System.Collections.Generic;
using Glory77.Models;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class TrustedCustomerRowVm
    {
        public int Id { get; set; }
        public string? Number { get; set; }
        public string Name { get; set; } = "";
        public string? StoreName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string Status { get; set; } = "فعال";

        public string? AgentName { get; set; }
        public decimal Balance { get; set; }
        public decimal LoanAmount { get; set; }
        public decimal InsuranceAmount { get; set; }

        public bool Connected { get; set; }
        public DeviceType DeviceType { get; set; }
        public string Currency { get; set; } = "YER";
        public string? CurrencyName { get; set; }

        public DateTime CreatedAt { get; set; }
        public string? PriceGroupName { get; set; }
        public string? CommissionGroupName { get; set; }
        public string? AppVersion { get; set; }

        // Fields for TrustedCustomers View compatibility
        public string? RegNo { get; set; }
        public string? RegType { get; set; }
        public string? RegDate { get; set; }
        public string? RegPlace { get; set; }
        public int? TrustedCustomerId { get; set; }
    }

    public class TrustedCustomersIndexVm
    {
        public List<TrustedCustomerRowVm> Customers { get; set; } = new List<TrustedCustomerRowVm>();
    }
}
