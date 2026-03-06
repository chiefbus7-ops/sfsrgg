using System.ComponentModel.DataAnnotations;
namespace ASP.Net_Core_MVC.Full.Models
{
    public class BranchCreateVm
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "اسم الفرع مطلوب")]
        [StringLength(100)]
        public string Name { get; set; }
        
        [Required(ErrorMessage = "رقم التلفون مطلوب")]
        [StringLength(20)]
        public string PhoneNumber { get; set; }
        
        [Required(ErrorMessage = "عنوان الفرع مطلوب")]
        [StringLength(200)]
        public string Address { get; set; }
        
        [Required(ErrorMessage = "اسم المدير مطلوب")]
        [StringLength(100)]
        public string ManagerName { get; set; }
        
        public string Description { get; set; }
        public string BankDetails { get; set; }
        public string Terms { get; set; }
        public string Instructions { get; set; }
        public string HeaderRight { get; set; }
        public string HeaderLeft { get; set; }
    }
}
