using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inspinia.Models
{
    [Table("journal_sources")]
    public class JournalSource
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
    }
}
