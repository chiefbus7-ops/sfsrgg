using System;

namespace Inspinia.Models
{
    public class DataItem
    {
        public int Id { get; set; }
        public string Service { get; set; }
        public string Device { get; set; }
        public string Card { get; set; }
        public string ExecutionLink { get; set; }
        public string PhoneNumber { get; set; }
        public string SimOrDevice { get; set; }
        public DateTime SubmissionDate { get; set; }
        public string Review { get; set; }
        public string Readiness { get; set; }
        public string Customer { get; set; }
        public decimal ProcessPrice { get; set; }
        public decimal ActualPrice { get; set; }
        public decimal AdditionalAmount { get; set; }
        public decimal Cost { get; set; }
        public string Currency { get; set; }
        public string CustomerNumber { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
        public DateTime CreatedDate { get; set; }
        public int Status { get; set; }
        public string Notes { get; set; }
    }
}