using System;
using System.Collections.Generic;
using ASP.Net_Core_MVC.Full.Models;

namespace ASP.Net_Core_MVC.Full.Models
{
    public class EmployeesIndexVm
    {
        public List<EmployeeModel> Employees { get; set; } = new List<EmployeeModel>();
        public List<PermissionVm> Permissions { get; set; } = new List<PermissionVm>();
        public List<PermissionCategoryVm> PermissionCategories { get; set; } = new List<PermissionCategoryVm>();
    }
}