using System.Collections.Generic;

namespace Glory77.Models
{
    public class UserPermissionsSaveDto
    {
        public int UserId { get; set; }
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}
