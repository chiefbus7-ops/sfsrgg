using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Glory77.Models
{
    public class BasicSettingsIndexVm
    {
        public List<BasicSetting> Items { get; set; } = new();
        public List<SelectListItem> Services { get; set; } = new();
        public List<SelectListItem> CommissionAccounts { get; set; } = new();
        public BasicSetting? BasicSetting { get; set; }
    }
}
