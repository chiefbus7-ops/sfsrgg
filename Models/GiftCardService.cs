using System;

namespace Glory77.Models
{
    public class GiftCardService
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public decimal CategoryPrice { get; set; }
        public decimal CategoryPriceUSD { get; set; }
        public string Service { get; set; } = string.Empty;
        public string? UnifiedLinkNumber { get; set; }
        public string LinkNumber { get; set; } = string.Empty;
        public decimal? LinkAmount { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
