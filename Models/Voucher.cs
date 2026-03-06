using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("vouchers")]
    public class Voucher
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("voucher_number")]
        [Required]
        [StringLength(50)]
        public string VoucherNumber { get; set; } = string.Empty;
        
        [Column("sequence")]
        public int Sequence { get; set; }
        
        [Column("voucher_type")]
        [StringLength(50)]
        public string VoucherType { get; set; } = string.Empty;
        
        [Column("voucher_date")]
        public DateTime VoucherDate { get; set; }
        
        [Column("reference")]
        [StringLength(100)]
        public string? Reference { get; set; }
        
        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }
        
        [Column("created_by")]
        [StringLength(100)]
        public string? CreatedBy { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<VoucherEntry> Entries { get; set; } = new List<VoucherEntry>();
    }
}
