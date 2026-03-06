using System;
using System.Collections.Generic;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class DataModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public DateTime CreationDate { get; set; }
        public int Status { get; set; }
        public string Department { get; set; } = string.Empty;
        public string User { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}