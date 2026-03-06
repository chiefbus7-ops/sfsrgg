namespace Glory77.Models
{
    public enum UserRole
    {
        موظف = 1,      // Employee
        عميل = 2,      // Client/Customer
        مدير = 3,      // Manager/Admin
        وكيل = 4,      // Agent
        مزود = 5       // Provider/Supplier
    }

    public static class UserRoleExtensions
    {
        public static string GetDisplayName(this UserRole role)
        {
            return role switch
            {
                UserRole.موظف => "موظف",
                UserRole.عميل => "عميل",
                UserRole.مدير => "مدير",
                UserRole.وكيل => "وكيل",
                UserRole.مزود => "مزود",
                _ => "غير محدد"
            };
        }

        public static string GetEnglishName(this UserRole role)
        {
            return role switch
            {
                UserRole.موظف => "Employee",
                UserRole.عميل => "Client",
                UserRole.مدير => "Admin",
                UserRole.وكيل => "Agent",
                UserRole.مزود => "Provider",
                _ => "Unknown"
            };
        }
    }
}