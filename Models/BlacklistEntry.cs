using System;
using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class BlacklistEntry
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Phone { get; set; }

        [MaxLength(200)]
        public string Reason { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [MaxLength(100)]
        public string CreatedBy { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
