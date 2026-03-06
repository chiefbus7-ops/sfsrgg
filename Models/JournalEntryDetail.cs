namespace Glory77.Models
{
    public class JournalEntryDetail
    {
        public int Id { get; set; }
        public int JournalEntryId { get; set; }
        public int AccountId { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string Currency { get; set; } = string.Empty;
        
        public int? VoucherId { get; set; }
        public int? CustomerId { get; set; }
        public decimal? ExchangeRate { get; set; }
        public string? CostCenter { get; set; }
        public string? LineDescription { get; set; }
        
        public JournalEntry? JournalEntry { get; set; }
        public Account? Account { get; set; }
        public FeedingVoucher? Voucher { get; set; }
        public Customer? Customer { get; set; }
    }
}
