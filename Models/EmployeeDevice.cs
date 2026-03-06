using System;

namespace Glory77.Models
{
    public class EmployeeDevice
    {
        public long Id { get; set; }
        public long EmployeeId { get; set; }
        public string DeviceNumber { get; set; } = "";
        public long? CreatedByEmployeeId { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public string? EmployeeName { get; set; }
    }
}
