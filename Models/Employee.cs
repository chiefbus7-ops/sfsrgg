using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("employees")]
    public class Employee
    {
        [Key]
        [Column("id")]
        public long Id { get; set; }

        [Required]
        [StringLength(200)]
        [Column("full_name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        [Column("phone_number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [StringLength(150)]
        [Column("email")]
        public string? Email { get; set; }

        [Column("account_id")]
        public long? AccountId { get; set; }

        [StringLength(200)]
        [Column("account_name")]
        public string? AccountName { get; set; }

        [StringLength(100)]
        [Column("username")]
        public string? Username { get; set; }

        [Column("password_hash")]
        public string? PasswordHash { get; set; }

        [Column("is_system_user")]
        public bool IsSystemUser { get; set; } = false;

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        [StringLength(100)]
        [Column("created_by")]
        public string? CreatedBy { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }

        [Column("last_login_at")]
        public DateTime? LastLoginAt { get; set; }

        [Column("notes")]
        public string? Notes { get; set; }
    }
}
