using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("currencies")]
    public class Currency
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        [Column("code")]
        public string Code { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        [Column("name_ar")]
        public string NameAr { get; set; } = string.Empty;

        [MaxLength(100)]
        [Column("name_en")]
        public string? NameEn { get; set; }

        [MaxLength(10)]
        [Column("symbol")]
        public string? Symbol { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; } = true;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
