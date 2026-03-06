using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    /// <summary>
    /// يمثل إعدادات توليد أرقام السندات
    /// </summary>
    [Table("settings_receipts")]
    public class ReceiptSetting
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("receipt_prefix")]
        [StringLength(10)]
        public string ReceiptPrefix { get; set; } = "IN-";

        [Column("receipt_next_number")]
        public int ReceiptNextNumber { get; set; } = 1;
    }
}