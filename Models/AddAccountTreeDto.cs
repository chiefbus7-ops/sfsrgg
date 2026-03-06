using System.ComponentModel.DataAnnotations;

namespace Glory77.Models
{
    public class AddAccountTreeDto
    {
        [Required]
        public string Name { get; set; }
        public string AccountNumber { get; set; }
        [Required]
        public int ParentId { get; set; }
        [Required]
        public int AccountType { get; set; }
        [Required]
        public int AccountNature { get; set; }
        public int? Side { get; set; }
        public int? GroupId { get; set; }
        public int? EmployeeId { get; set; }
    }
}