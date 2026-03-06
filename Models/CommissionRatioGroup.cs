using System;

namespace Inspinia.Models
{
    public class CommissionRatioGroup
    {
        public int Id { get; set; }
        public string GroupName { get; set; }
        public string PricingGroupName { get; set; }
        public decimal AmountFrom { get; set; }
        public decimal AmountTo { get; set; }
        public decimal? Mobile { get; set; }
        public decimal? Mtn { get; set; }
        public decimal? Sabafon { get; set; }
        public decimal? Y { get; set; }
        public decimal? MobileWholesale { get; set; }
        public decimal? MtnWholesale { get; set; }
        public decimal? SabafonWholesale { get; set; }
        public decimal? LandlineInternet { get; set; }
        public decimal? Phone { get; set; }
        public decimal? SabafonSouth { get; set; }
        public decimal? AdenNet { get; set; }
        public string Description { get; set; }
        public decimal RatioPercentage { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public int Status { get; set; }
        public string Notes { get; set; }
    }
}
