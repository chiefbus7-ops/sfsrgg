using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    public class PricingRatioByAmount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(200)]
        public string GroupName { get; set; } = string.Empty;

        [MaxLength(200)]
        public string ServiceName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Network { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal MinAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal MaxAmount { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Mobile { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal YOU { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal YOUPackages { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Safafon { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal WiFi { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal MobileWholesale { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal YOUWholesale { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal SafafonWholesale { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Internet { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Landline { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal MobileRecharge { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal MoneyTransfer { get; set; }
    }
}
