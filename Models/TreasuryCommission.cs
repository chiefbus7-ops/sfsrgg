using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("treasury_commissions")]
    public class TreasuryCommission
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("app_id")]
        public int? AppId { get; set; }

        [Column("app_name")]
        [MaxLength(200)]
        public string? AppName { get; set; }

        [Column("group_name")]
        [MaxLength(200)]
        public string? GroupName { get; set; }

        [Column("amount_from")]
        public decimal AmountFrom { get; set; }

        [Column("amount_to")]
        public decimal AmountTo { get; set; }

        [Column("commission_value")]
        public decimal CommissionValue { get; set; }

        [Column("is_percent")]
        public bool IsPercent { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
