using System;
using System.Collections.Generic;

namespace Glory77.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public DateTime EntryDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string CreatedBy { get; set; } = string.Empty;
        public List<JournalEntryDetail> Details { get; set; } = new List<JournalEntryDetail>();
    }
}