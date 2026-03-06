using Microsoft.AspNetCore.Mvc;
using Glory77.Models;

namespace Inspinia.Models
{
    public class LoginViewModel
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool RememberMe { get; set; }
        public string? CaptchaCode { get; set; }
        public UserRole UserType { get; set; } = UserRole.موظف; // Default to employee
    }

    public class DummyUser
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Name { get; set; }
    }
}