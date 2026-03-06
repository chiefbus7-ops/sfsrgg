using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;

namespace Glory77.Models
{
    public class ServiceDropdownModel
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Placeholder { get; set; } = "";
        public bool IsRequired { get; set; }
        public IEnumerable<SelectListItem> Items { get; set; } = new List<SelectListItem>();
        public string? SelectedValue { get; set; }
    }
}
