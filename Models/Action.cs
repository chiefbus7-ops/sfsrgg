using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("actions")]
    public class AppAction
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Column("code")]
        public string Code { get; set; } = string.Empty;

        [Required]
        [StringLength(255)]
        [Column("name_ar")]
        public string NameAr { get; set; } = string.Empty;
    }
}
