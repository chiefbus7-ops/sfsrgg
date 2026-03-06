using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("providers_incoming_orders")]
    public class ProviderIncomingOrder
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long Id { get; set; }
        
        [Column("number")]
        [MaxLength(100)]
        public string? Number { get; set; }
        
        [Column("provider_id")]
        public int? ProviderId { get; set; }
        public Provider? Provider { get; set; }
        
        [Column("amount")]
        public decimal Amount { get; set; }
        
        [Column("remittance_company_id")]
        public int? RemittanceCompanyId { get; set; }
        public RemittanceCompany? RemittanceCompany { get; set; }
        
        [Column("sender_name")]
        [MaxLength(200)]
        public string? SenderName { get; set; }
        
        [Column("sender_mobile")]
        [MaxLength(50)]
        public string? SenderMobile { get; set; }
        
        [Column("receiver_name")]
        [MaxLength(200)]
        public string? ReceiverName { get; set; }
        
        [Column("receiver_mobile")]
        [MaxLength(50)]
        public string? ReceiverMobile { get; set; }
        
        [Column("note")]
        [MaxLength(1000)]
        public string? Note { get; set; }
        
        [Column("remittance_number")]
        [MaxLength(200)]
        public string? RemittanceNumber { get; set; }
        
        [Column("voucher_number")]
        [MaxLength(200)]
        public string? VoucherNumber { get; set; }
        
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Column("reply")]
        public string? Reply { get; set; }
        
        [Column("system_status")]
        [MaxLength(100)]
        public string? SystemStatus { get; set; }
        
        [Column("provider_status")]
        [MaxLength(100)]
        public string? ProviderStatus { get; set; }
        
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
