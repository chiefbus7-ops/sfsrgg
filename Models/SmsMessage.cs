using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inspinia.Models
{
    [Table("sms_messages")]
    public class SmsMessage
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        [Column("sender")]
        public string Sender { get; set; }

        [Required]
        [Column("message")]
        public string Message { get; set; }

        [MaxLength(50)]
        [Column("time")]
        public string Time { get; set; }

        [MaxLength(100)]
        [Column("device_id")]
        public string DeviceId { get; set; }

        [MaxLength(100)]
        [Column("network")]
        public string Network { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [MaxLength(50)]
        [Column("status")]
        public string Status { get; set; } = "pending";
    }
}
