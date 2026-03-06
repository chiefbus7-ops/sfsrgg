using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("providers_feeding_settings")]
    public class ProviderFeedingSetting
    {
        [Key]
        [Column("id")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Column("provider_id")]
        public int ProviderId { get; set; }

        [Column("min_balance")]
        public decimal MinBalance { get; set; }

        [Column("feed_amount")]
        public decimal FeedAmount { get; set; }

        [Column("transfer_company_id")]
        public int TransferCompanyId { get; set; }

        [Column("sender_name")]
        [StringLength(200)]
        public string SenderName { get; set; } = "";

        [Column("sender_mobile")]
        [StringLength(50)]
        public string SenderMobile { get; set; } = "";

        [Column("receiver_name")]
        [StringLength(200)]
        public string ReceiverName { get; set; } = "";

        [Column("receiver_mobile")]
        [StringLength(50)]
        public string ReceiverMobile { get; set; } = "";

        [Column("transfer_note")]
        [StringLength(500)]
        public string? TransferNote { get; set; }

        [Column("client_account")]
        [StringLength(200)]
        public string? ClientAccount { get; set; }

        [Column("notify_account_numbers")]
        public string? NotifyAccountNumbers { get; set; }

        [Column("notify_receiver_mobile")]
        [StringLength(50)]
        public string? NotifyReceiverMobile { get; set; }

        [Column("notify_my_mobile")]
        [StringLength(50)]
        public string? NotifyMyMobile { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("provider_approval")]
        [StringLength(100)]
        public string ProviderApproval { get; set; } = "بانتظار الموافقة";
    }
}
