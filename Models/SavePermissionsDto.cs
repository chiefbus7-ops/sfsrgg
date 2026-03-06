using System.Collections.Generic;

namespace Glory77.Models
{
    public class SavePermissionsDto
    {
        public long EmployeeId { get; set; }
        public List<SelectedPermissionDto> Selected { get; set; } = new List<SelectedPermissionDto>();
    }
}
