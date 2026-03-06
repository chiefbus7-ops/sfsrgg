using System;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class TrustedCustomerCreateVm
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string RegNo { get; set; }
        public string RegType { get; set; }
        public string RegDate { get; set; }
        public string RegPlace { get; set; }
        public string BirthDate { get; set; }
    }
}
