using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("system_connection_networks")]
    public class SystemConnectionNetwork
    {
        [Column("id")]
        public int Id { get; set; }
        
        [Column("system_connection_id")]
        public int SystemConnectionId { get; set; }
        
        public SystemConnection SystemConnection { get; set; } = null!;
        
        [Column("name")]
        public string Name { get; set; } = "";
    }
}
