using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using ASP.Net_Core_MVC.Full.Models;
using Inspinia.Services;

namespace Inspinia.ViewComponents
{
    public class PermissionTreeViewComponent : ViewComponent
    {
        private readonly DatabasePermissionsService _databasePermissionsService;

        public PermissionTreeViewComponent(DatabasePermissionsService databasePermissionsService)
        {
            _databasePermissionsService = databasePermissionsService;
        }

        public IViewComponentResult Invoke(int employeeId)
        {
            // Get all pages and permissions
            var pages = _databasePermissionsService.GetAllPages();
            var allPermissions = _databasePermissionsService.GetAllPermissions();
            var employeePermissions = _databasePermissionsService.GetEmployeePermissions(employeeId);
            
            // Group permissions by page
            var pagePermissions = new List<PagePermissionGroup>();
            
            foreach (var page in pages)
            {
                var pagePermissionsList = allPermissions
                    .Where(p => p.PageId == page.PageId)
                    .Select(p => new PermissionWithStatus
                    {
                        PermissionId = p.PermissionId,
                        Key = p.Key,
                        DisplayName = p.DisplayName,
                        IsSelected = employeePermissions.Any(ep => ep.PermissionId == p.PermissionId && ep.IsSelected)
                    })
                    .ToList();
                
                if (pagePermissionsList.Any())
                {
                    pagePermissions.Add(new PagePermissionGroup
                    {
                        PageId = page.PageId,
                        PageKey = page.PageKey,
                        PageTitle = page.PageTitle,
                        Permissions = pagePermissionsList
                    });
                }
            }
            
            var model = new PermissionTreeViewModel
            {
                EmployeeId = employeeId,
                PagePermissions = pagePermissions
            };
            
            return View(model);
        }
    }

    public class PermissionTreeViewModel
    {
        public int EmployeeId { get; set; }
        public List<PagePermissionGroup> PagePermissions { get; set; } = new List<PagePermissionGroup>();
    }

    public class PagePermissionGroup
    {
        public int PageId { get; set; }
        public string PageKey { get; set; }
        public string PageTitle { get; set; }
        public List<PermissionWithStatus> Permissions { get; set; } = new List<PermissionWithStatus>();
    }

    public class PermissionWithStatus
    {
        public int PermissionId { get; set; }
        public string Key { get; set; }
        public string DisplayName { get; set; }
        public bool IsSelected { get; set; }
    }
}