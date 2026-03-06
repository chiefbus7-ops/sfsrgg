using System.Collections.Generic;
using Glory77.Models;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class BranchesIndexVm
    {
        public List<object> TreeData { get; set; } = new List<object>();
        public List<Branch> Branches { get; set; } = new List<Branch>();
        public List<User> Users { get; set; } = new List<User>();
    }
}
