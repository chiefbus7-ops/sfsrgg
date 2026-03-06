using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    // يمثل صندوقًا ماليًا (مثل الكريمي، الصارم، نقد، آجل)
    public class CashBox
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Code { get; set; } // رقم الصندوق

        [MaxLength(500)]
        public string? Description { get; set; }

        // ربط نظامي بالحساب المرتبط بالصندوق
        public int? AccountId { get; set; }
        [ForeignKey(nameof(AccountId))]
        public Account? Account { get; set; }
    }
}
