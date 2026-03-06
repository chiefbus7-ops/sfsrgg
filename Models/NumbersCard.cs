using System;

namespace Glory77.Models
{
    public class NumbersCard
    {
        public int Id { get; set; }
        public string CardOrNumber { get; set; } = string.Empty;
        public string Service { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public decimal? Price { get; set; }
        public string? SaleStatus { get; set; }
        public string? Customer { get; set; }
        public DateTimeOffset? AddedAt { get; set; }
        public DateTimeOffset? PreparedAt { get; set; }
        public string? GroupId { get; set; }
        public string? SerialFrom { get; set; }
        public string? SerialTo { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
