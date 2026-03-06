using System;
using System.ComponentModel.DataAnnotations;
using Inspinia.Models;
using Glory77.Models;

namespace Glory77.Models
{
    public class CustomerJournal
    {
        public int Id { get; set; }
        
        [Required]
        public int CustomerId { get; set; }
        
        [Required]
        public DateTime Date { get; set; }
        
        public decimal Credit { get; set; } // دائن
        public decimal Debit { get; set; }  // مدين
        
        [Required]
        public int CurrencyId { get; set; }
        
        [Required]
        public int SourceId { get; set; }
        
        public string? Note { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        
        // Navigation properties
        public Customer Customer { get; set; }
        public Currency? Currency { get; set; }
        public Account? Source { get; set; }
    }
}
