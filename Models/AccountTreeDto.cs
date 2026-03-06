namespace Glory77.Models
{
    public class AccountTreeDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string ParentAccount { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Entity { get; set; } = string.Empty;
        public string Nature { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
    }
}