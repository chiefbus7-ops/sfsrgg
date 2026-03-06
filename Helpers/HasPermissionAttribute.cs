using System;
using System.Linq;
using Glory77.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.DependencyInjection;

namespace Glory77.Helpers
{
    public class HasPermissionAttribute : Attribute, IAuthorizationFilter
    {
        private readonly string _module;
        private readonly string _permission;
        private readonly string _permissionCode;

        public HasPermissionAttribute(string module, string permission)
        {
            _module = module;
            _permission = permission;
            _permissionCode = string.Empty;
        }

        public HasPermissionAttribute(string permissionCode)
        {
            _permissionCode = permissionCode;
            _module = string.Empty;
            _permission = string.Empty;
        }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var db = context.HttpContext.RequestServices.GetRequiredService<ApplicationDbContext>();
            var userIdClaim = context.HttpContext.User?.FindFirst("UserId")?.Value;
            var employeeIdClaim = context.HttpContext.User?.FindFirst("EmployeeId")?.Value;
            var hasPermission = false;

            if (!string.IsNullOrEmpty(userIdClaim))
            {
                var userId = int.Parse(userIdClaim);
                if (!string.IsNullOrEmpty(_permissionCode))
                {
                    hasPermission =
                        (from up in db.UserPermissionLinks
                         join p in db.Permissions on up.PermissionId equals p.Id
                         join m in db.Modules on p.ModuleId equals m.Id
                         where (m.Key + "." + p.Code) == _permissionCode && up.UserId == userId
                         select up).Any();
                }
                else
                {
                    hasPermission =
                        (from up in db.UserPermissionLinks
                         join p in db.Permissions on up.PermissionId equals p.Id
                         join m in db.Modules on p.ModuleId equals m.Id
                         where m.Key == _module && p.Code == _permission && up.UserId == userId
                         select up).Any();
                }
            }
            else if (!string.IsNullOrEmpty(employeeIdClaim))
            {
                var employeeId = long.Parse(employeeIdClaim);
                if (!string.IsNullOrEmpty(_permissionCode))
                {
                    hasPermission =
                        (from ep in db.EmployeePermissionLinks
                         join p in db.Permissions on ep.PermissionId equals p.Id
                         join m in db.Modules on p.ModuleId equals m.Id
                         where (m.Key + "." + p.Code) == _permissionCode && ep.EmployeeId == employeeId
                         select ep).Any();
                }
                else
                {
                    hasPermission =
                        (from ep in db.EmployeePermissionLinks
                         join p in db.Permissions on ep.PermissionId equals p.Id
                         join m in db.Modules on p.ModuleId equals m.Id
                         where m.Key == _module && p.Code == _permission && ep.EmployeeId == employeeId
                         select ep).Any();
                }
            }

            if (!hasPermission)
                context.Result = new ForbidResult();
        }
    }
}
