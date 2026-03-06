using System;
using System.Collections.Generic;

namespace Glory77.Models
{
    public class PrivateSettingsIndexVm
    {
        public PrivateSetting PrivateSetting { get; set; }
        public List<object> TreeData { get; set; } = new List<object>();
    }
}