using System;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class AddTrustedCustomerVm
    {
        public string Name { get; set; }
        public string StoreName { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }

        public bool IsAgent { get; set; }
        public string AgentName { get; set; }

        public string Currency { get; set; }
    }
}