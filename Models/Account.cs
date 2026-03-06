namespace Glory77.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public int? ParentId { get; set; }
        public string AccountType { get; set; } = string.Empty;
        public decimal Balance { get; set; }
        public int? CustomerId { get; set; }
        public string Currency { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Additional properties for Account Tree
        public int? Side { get; set; }
        public int? AccountNature { get; set; }
        public int? GroupId { get; set; }
        public int? EmployeeId { get; set; }
        
        // Navigation property
        public virtual Account Parent { get; set; }
    }
}