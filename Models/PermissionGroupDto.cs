using System.Collections.Generic;

namespace Glory77.Models
{
    public class PermissionGroupDto
    {
        public int ModuleId { get; set; }
        public string ModuleName { get; set; } = string.Empty;
        public List<PermissionItemDto> Permissions { get; set; } = new List<PermissionItemDto>();
    }
}
