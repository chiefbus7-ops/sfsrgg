namespace Glory77.Models
{
    public class ReservedAccountRule
    {
        public int Id { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public string ForcedAccountNumber { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}