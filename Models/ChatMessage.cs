using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("chat_messages")]
    public class ChatMessage
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("sender_id")]
        [Required]
        public int SenderId { get; set; }

        [Column("receiver_id")]
        [Required]
        public int ReceiverId { get; set; }

        [Column("message")]
        [Required]
        public string Message { get; set; } = string.Empty;

        [Column("created_at")]
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}