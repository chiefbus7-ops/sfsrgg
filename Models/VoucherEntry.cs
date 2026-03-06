using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("voucher_entries")]
    public class VoucherEntry
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }
        
        [Column("voucher_id")]
        public int VoucherId { get; set; }
        
        [Column("account_type")]
        [StringLength(50)]
        public string? AccountType { get; set; }
        
        [Column("account_id")]
        public int AccountId { get; set; }
        
        [Column("customer_id")]
        public int? CustomerId { get; set; }
        
        [Column("debit")]
        public decimal Debit { get; set; }
        
        [Column("credit")]
        public decimal Credit { get; set; }
        
        [Column("currency")]
        [StringLength(10)]
        public string? Currency { get; set; }
        
        [Column("exchange_rate")]
        public decimal ExchangeRate { get; set; } = 1;
        
        [Column("cost_center")]
        [StringLength(100)]
        public string? CostCenter { get; set; }
        
        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [ForeignKey("VoucherId")]
        public Voucher Voucher { get; set; } = null!;
    }
}