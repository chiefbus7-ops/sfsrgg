using System;
namespace Glory77.Models
{
    public class EditCustomerDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string? StoreName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? Address { get; set; }
        public string AccountCurrency { get; set; } = "YER";
        public int? AgentId { get; set; }
        public int? ParentAccountId { get; set; }
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}
