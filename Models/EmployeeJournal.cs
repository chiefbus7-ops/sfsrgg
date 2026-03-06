using System;
using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class EmployeeJournal
    {
        public int Id { get; set; }
        
        [Required]
        public int EmployeeId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        public decimal Credit { get; set; } // لكم
        public decimal Debit { get; set; }  // عليكم
        
        public bool IsDeposit { get; set; }
        public decimal? DepositAmount { get; set; }
        
        [Required]
        [StringLength(500)]
        public string Note { get; set; }
        
        public DateTime CreatedAt { get; set; }
        
        [Required]
        [StringLength(100)]
        public string CreatedBy { get; set; }
        
        public DateTime? UpdatedAt { get; set; }
    }
}
