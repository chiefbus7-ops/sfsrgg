using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Glory77.Models;

namespace Glory77.Models
{
    /// <summary>
    /// يمثل كيان سند التحويل بين الحسابات في قاعدة البيانات
    /// </summary>
    [Table("account_transfers")]
    public class AccountTransfer
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("from_account")]
        [Required]
        [StringLength(150)]
        public string FromAccount { get; set; } = string.Empty;

        [Column("to_account")]
        [Required]
        [StringLength(150)]
        public string ToAccount { get; set; } = string.Empty;

        [Column("amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [Column("transfer_date")]        
        public DateTime TransferDate { get; set; } = DateTime.Now;

        [Column("statement")]
        [StringLength(500)]
        public string? Statement { get; set; }

        [NotMapped]
        [StringLength(10)]
        public string Currency { get; set; } = "YER";

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Column("employee_id")]
        public long? EmployeeId { get; set; }

        public Employee? Employee { get; set; }
    }
}
