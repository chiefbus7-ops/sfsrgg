using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("warehouses")]
    public class Warehouse
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(255)]
        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [MaxLength(255)]
        [Column("account_name")]
        public string? AccountName { get; set; }

        [MaxLength(100)]
        [Column("account_number")]
        public string? AccountNumber { get; set; }

        [Column("is_main_direct")]
        public bool IsMainDirect { get; set; } = false;

        [MaxLength(255)]
        [Column("account_source")]
        public string? AccountSource { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.SpecifyKind(DateTime.Now, DateTimeKind.Unspecified);
    }
}
