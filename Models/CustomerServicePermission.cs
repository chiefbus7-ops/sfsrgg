using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("CustomerServicePermissions")]
    public class CustomerServicePermission
    {
        public int CustomerId { get; set; }

        [ForeignKey("CustomerId")]
        public virtual Customer Customer { get; set; }

        [Required]
        [StringLength(100)]
        public string ServiceKey { get; set; }

        public bool IsEnabled { get; set; } = true;
    }
}
