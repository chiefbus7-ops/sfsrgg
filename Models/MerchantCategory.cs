using System;

namespace Glory77.Models
{
    public class MerchantCategory
    {
        public int Id { get; set; }
        public string ItemNumber { get; set; }
        public string ExtraNumbers { get; set; }
        public string Name { get; set; }
        public decimal DefaultSalePrice { get; set; }
        public decimal? DefaultPurchasePrice { get; set; }
        public int? NetworkId { get; set; }
        public long? ServiceId { get; set; }
        public string ItemType { get; set; }
        public bool? DateBased { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
