using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("service_category_services")]
    public class ServiceCategoryService
    {
        [Column("category_id")]
        public long CategoryId { get; set; }
        public ServiceCategory Category { get; set; } = null!;

        [Column("service_id")]
        public long ServiceId { get; set; }
        public Service Service { get; set; } = null!;
    }
}
