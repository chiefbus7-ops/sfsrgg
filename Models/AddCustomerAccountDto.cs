using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class AddCustomerAccountDto
    {
        [Required]
        public string AccountCurrency { get; set; }
        public int? ParentAccountId { get; set; }

        [Required]
        public string CustomerName { get; set; }
        [Required]
        public string StoreName { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Address { get; set; }

        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
    }
}