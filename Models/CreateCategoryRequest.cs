using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace Glory77.Models
{
    public class CreateCategoryRequest
    {
        public string Name { get; set; } = null!;
        public string Network { get; set; } = null!;
        public string DisplayType { get; set; } = "icon";
        public string? IconClass { get; set; }
        public string IconColor { get; set; } = "#000000";
        public string IconBgColor { get; set; } = "#000000";
        public string TextColor { get; set; } = "#000000";
        public string TextBgColor { get; set; } = "#000000";
        public string? GameNotes { get; set; }
        public List<long> ServiceIds { get; set; } = new();
        public List<long> GameIds { get; set; } = new();
        public IFormFile? Image { get; set; }
    }
}
