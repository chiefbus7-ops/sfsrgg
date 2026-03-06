using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("Customers")]
    public class Customer
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Name { get; set; } = "";

        [StringLength(200)]
        public string? StoreName { get; set; }

        [StringLength(50)]
        public string? Phone { get; set; }

        [StringLength(300)]
        public string? Address { get; set; }

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "فعال";

        public bool IsAgent { get; set; }

        public int? AgentId { get; set; }

        [ForeignKey("AgentId")]
        public Customer? Agent { get; set; }

        [Required]
        [StringLength(10)]
        public string Currency { get; set; } = "YER";

        [Column(TypeName = "decimal(18,2)")]
        public decimal Balance { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal LoanAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal InsuranceAmount { get; set; }

        public int? AccountId { get; set; }
        
        public int? ParentAccountId { get; set; }
        
        public bool Connected { get; set; }

        public DeviceType DeviceType { get; set; } = DeviceType.Unknown;

        public int? PriceGroupId { get; set; }

        public int? CommissionGroupId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual CustomerUser? User { get; set; }

        public virtual ICollection<CustomerDevice> Devices { get; set; } = new List<CustomerDevice>();

        public virtual ICollection<CustomerIpDomain> IpDomains { get; set; } = new List<CustomerIpDomain>();
        
        public virtual ICollection<CustomerServicePermission> ServicePermissions { get; set; } = new List<CustomerServicePermission>();

        [NotMapped]
        public string Number => Id.ToString();
    }

    public enum DeviceType { Unknown = 0, Mobile = 1, Desktop = 2 }
}
