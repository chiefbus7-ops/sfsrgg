using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("CustomerIpDomains")]
    public class CustomerIpDomain
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; } = null!;

        [Required]
        [StringLength(200)]
        public string Value { get; set; } = ""; // IP or Domain

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
