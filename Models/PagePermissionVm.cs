using System;
using System.Collections.Generic;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class PagePermissionVm
    {
        public string PageKey { get; set; } = string.Empty;
        public string PageTitle { get; set; } = string.Empty;
        public List<PermissionOptionVm> Options { get; set; } = new List<PermissionOptionVm>();
    }
}