using System;

namespace Inspinia.Models
{
    public class MessageWhatsAppDevice
    {
        public int Id { get; set; }
        public string DeviceNumber { get; set; }
        public string PhoneNumber { get; set; }
        public int? QueueNumber { get; set; }
        public int Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public string Notes { get; set; }
    }
}
