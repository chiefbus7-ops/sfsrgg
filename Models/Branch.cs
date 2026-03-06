using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    public class Branch
    {
        public int Id { get; set; }
        
        [Required(ErrorMessage = "اسم الفرع مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }
        
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        
        
        [StringLength(200)]
        public string Address { get; set; }
        
        public string Description { get; set; }

        [StringLength(100)]
        public string ManagerName { get; set; }

        public string BankDetails { get; set; }

        public string Terms { get; set; }

        public string Instructions { get; set; }

        public string HeaderRight { get; set; }

        public string HeaderLeft { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? UpdatedAt { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
