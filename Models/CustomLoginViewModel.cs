using Glory77.Models;
using Newtonsoft.Json;
using System;

namespace Inspinia.Models
{
    public class CustomLoginViewModel
    {
        public string? Email { get; set; }
        public string? Password { get; set; }
        public bool RememberMe { get; set; }
        public string? CaptchaCode { get; set; }
        
        // Handle both string and integer values for UserType
        public string? UserType { get; set; }
        
        // This will be populated if UserType is sent as an integer
        public int? UserTypeInt { get; set; }

        // Convert to regular LoginViewModel
        public LoginViewModel ToLoginViewModel()
        {
            var model = new LoginViewModel
            {
                Email = this.Email,
                Password = this.Password,
                RememberMe = this.RememberMe,
                CaptchaCode = this.CaptchaCode
            };

            // Handle UserType conversion
            Console.WriteLine($"Converting UserType: {this.UserType}, UserTypeInt: {this.UserTypeInt}");
            
            // First check if we have a string value
            if (!string.IsNullOrEmpty(this.UserType))
            {
                Console.WriteLine($"Using string UserType: {this.UserType}");
                // Try to parse as enum first
                if (Enum.TryParse<UserRole>(this.UserType, out UserRole userType))
                {
                    Console.WriteLine($"Parsed as enum: {userType}");
                    model.UserType = userType;
                }
                else
                {
                    // Try to map English names to Arabic enum values
                    UserRole? mappedRole = this.UserType.ToLowerInvariant() switch
                    {
                        "employee" => UserRole.موظف,
                        "client" => UserRole.عميل,
                        "admin" => UserRole.مدير,
                        "agent" => UserRole.وكيل,
                        "provider" => UserRole.مزود,
                        _ => null
                    };
                    
                    if (mappedRole.HasValue)
                    {
                        Console.WriteLine($"Mapped English name to enum: {mappedRole.Value}");
                        model.UserType = mappedRole.Value;
                    }
                    else
                    {
                        // Default to client if parsing fails
                        Console.WriteLine("Failed to parse string UserType, defaulting to عميل");
                        model.UserType = UserRole.عميل;
                    }
                }
            }
            // Then check if we have an integer value
            else if (this.UserTypeInt.HasValue)
            {
                Console.WriteLine($"Using integer UserTypeInt: {this.UserTypeInt.Value}");
                model.UserType = this.UserTypeInt.Value switch
                {
                    1 => UserRole.موظف,
                    2 => UserRole.عميل,
                    3 => UserRole.مدير,
                    4 => UserRole.وكيل,
                    5 => UserRole.مزود,
                    _ => UserRole.عميل // Default to client
                };
                Console.WriteLine($"Mapped to enum: {model.UserType}");
            }
            else
            {
                // Default to employee if no UserType provided
                Console.WriteLine("No UserType provided, defaulting to موظف");
                model.UserType = UserRole.موظف;
            }

            Console.WriteLine($"Final UserType: {model.UserType}");
            return model;
        }
    }
}