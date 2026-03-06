using System;
using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class VoucherSequence
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(50)]
        public string VoucherType { get; set; } = null!;
        
        public int Year { get; set; }
        
        public int LastNumber { get; set; }
        
        public int LastSequence { get; set; }
        
        public DateTime UpdatedAt { get; set; }
    }
}
