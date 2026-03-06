using System;

namespace Glory77.Models
{
    public class RemittanceCompany
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LinkNumber { get; set; }
        public string Direction { get; set; }
        public bool DisableNetwork { get; set; }
        public string LinkCategory { get; set; }
        public string NetworkCategory { get; set; }
        public string BindingSide { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsActive { get; set; }
    }
}
