using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    public class CustomerDevice
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string DeviceId { get; set; } = "";
        public string? DeviceType { get; set; } // اختياري
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [ForeignKey("CustomerId")]
        public Customer Customer { get; set; } = null!;
    }
}
