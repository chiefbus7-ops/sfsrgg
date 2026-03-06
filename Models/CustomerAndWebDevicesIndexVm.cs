using System;
using System.Collections.Generic;
using Glory77.Models;

namespace Inspinia.Models
{
    public class CustomerAndWebDevicesIndexVm
    {
        public List<CustomerDevice> CustomerDevices { get; set; }
        public List<WebDevice> WebDevices { get; set; }
    }
}