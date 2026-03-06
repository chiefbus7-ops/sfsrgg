using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class AddCustomerRequest
    {
        [Required]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string StoreName { get; set; } = string.Empty;
        [Required]
        public string PhoneNumber { get; set; } = string.Empty;
        [Required]
        public string Address { get; set; } = string.Empty;
        [Required]
        public string AccountType { get; set; } = string.Empty;

        [Required]
        public string AccessType { get; set; } = string.Empty;

        public string? Agent { get; set; }

        // Record type: "عميل" أو "وكيل"
        public string? RecordType { get; set; }

        // Login credentials for agent creation
        public string? Username { get; set; }
        public string? Password { get; set; }
    }
}