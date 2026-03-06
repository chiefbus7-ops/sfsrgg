using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("service_category_games")]
    public class ServiceCategoryGame
    {
        [Column("category_id")]
        public long CategoryId { get; set; }
        public ServiceCategory Category { get; set; } = null!;

        [Column("game_id")]
        public long GameId { get; set; }
        public Game Game { get; set; } = null!;
    }
}
