using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("private_settings")]
    public class PrivateSetting
    {
        public int Id { get; set; }
        
        [Column("user_id")]
        public int UserId { get; set; }
        
        // Theme settings
        [Column("theme")]
        public string Theme { get; set; } = "light"; // light, dark, auto
        
        // Language settings
        [Column("language")]
        public string Language { get; set; } = "ar"; // ar, en
        
        // Notification settings
        [Column("email_notifications")]
        public bool EmailNotifications { get; set; } = true;
        
        [Column("sms_notifications")]
        public bool SmsNotifications { get; set; } = true;
        
        // Security settings
        [Column("two_factor_auth")]
        public bool TwoFactorAuth { get; set; } = false;
        
        // Privacy settings
        [Column("profile_visibility")]
        public string ProfileVisibility { get; set; } = "public"; // public, friends, private
        
        // Dashboard settings
        [Column("default_dashboard_view")]
        public string DefaultDashboardView { get; set; } = "summary"; // summary, detailed, custom
        
        // Localization settings
        [Column("time_zone")]
        public string TimeZone { get; set; } = "Asia/Aden";
        
        [Column("date_format")]
        public string DateFormat { get; set; } = "dd/MM/yyyy";
        
        // Timestamps
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        
        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}