using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    public class AdditionalCommission
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Group { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal FromAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ToAmount { get; set; }

        [Column(TypeName = "decimal(18,4)")]
        public decimal Percentage { get; set; }

        [MaxLength(400)]
        public string Networks { get; set; } = string.Empty;
    }
}
