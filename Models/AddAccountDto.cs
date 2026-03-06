using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class AddAccountDto
    {
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        public int? ParentId { get; set; }
        public int AccountType { get; set; }
        public int AccountNature { get; set; }
        public int? Side { get; set; }
        public int? GroupId { get; set; }
        public int? EmployeeId { get; set; }
    }
}