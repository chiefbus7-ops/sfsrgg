using System;
using System.Collections.Generic;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class PermissionVm
    {
        public string Key { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Group { get; set; } = string.Empty;
    }
}