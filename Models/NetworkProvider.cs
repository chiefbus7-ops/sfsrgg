using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("network_providers")]
    public class NetworkProvider
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(150)]
        [Column("display_name")]
        public string? DisplayName { get; set; }

        [Column("is_direct")]
        public bool IsDirect { get; set; } = true;

        [Column("sort_order")]
        public int SortOrder { get; set; } = 0;

        [Column("clearing_account_id")]
        public int ClearingAccountId { get; set; }

        [Column("fees_account_id")]
        public int? FeesAccountId { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;
    }
}
