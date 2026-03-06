using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("treasury_settings")]
    public class TreasurySetting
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

        [Column("api_url")]
        [MaxLength(500)]
        public string? ApiUrl { get; set; }

        [Column("account_number")]
        [MaxLength(100)]
        public string? AccountNumber { get; set; }

        [Column("username")]
        [MaxLength(150)]
        public string? Username { get; set; }

        [Column("password")]
        public string? Password { get; set; }

        [Column("source_account_id")]
        public int? SourceAccountId { get; set; }
        [ForeignKey("SourceAccountId")]
        public virtual Account? SourceAccount { get; set; }

        [Column("employee_id")]
        public long? EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public virtual Employee? Employee { get; set; }

        [Column("use_global_linking")]
        public bool UseGlobalLinking { get; set; } = false;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
