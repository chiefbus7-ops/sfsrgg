using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    /// <summary>
    /// يمثل سند مستودع
    /// </summary>
    [Table("warehouse_receipts")]
    public class WarehouseReceipt
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("receipt_number")]
        [Required]
        [StringLength(20)]
        public string ReceiptNumber { get; set; } = string.Empty;

        [Column("receipt_date")]
        public DateTime ReceiptDate { get; set; } = DateTime.Now;

        [Column("supplier_name")]
        [StringLength(255)]
        public string? SupplierName { get; set; }

        [Column("total")]
        [DataType(DataType.Currency)]
        public decimal Total { get; set; } = 0.00m;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}