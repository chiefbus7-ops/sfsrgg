using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("system_connections")]
    public class SystemConnection
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("provider_id")]
        public int? ProviderId { get; set; }
        
        // Navigation property
        [ForeignKey("ProviderId")]
        public virtual Provider? Provider { get; set; }

        [Column("connection_time")]
        public DateTime? ConnectionTime { get; set; }

        [Column("system_name")]
        [StringLength(255)]
        public string? SystemName { get; set; }

        [Column("connection_status")]
        [StringLength(50)]
        public string? ConnectionStatus { get; set; }

        [Column("last_check")]
        public DateTime? LastCheck { get; set; }

        [Column("response_time")]
        public int ResponseTime { get; set; } = 0;

        [Column("error_message")]
        public string? ErrorMessage { get; set; }

        [Column("provider_type")]
        [StringLength(100)]
        public string? ProviderType { get; set; }

        [Column("balance")]
        public decimal Balance { get; set; } = 0;

        [Column("supported_networks")]
        public string? SupportedNetworks { get; set; }

        [Column("direction")]
        [StringLength(50)]
        public string? Direction { get; set; }

        [Column("account_sources")]
        public string? AccountSources { get; set; }

        [Column("employees")]
        public string? Employees { get; set; }

        [Column("alert_settings")]
        public string? AlertSettings { get; set; }

        [Column("suspension_settings")]
        public string? SuspensionSettings { get; set; }

        [Column("created_at")]
        [Required]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("api_no")]
        [StringLength(100)]
        public string? ApiNo { get; set; }
        
        [Column("username")]
        [StringLength(150)]
        public string? Username { get; set; }
        
        [Column("token")]
        public string? Token { get; set; }
        
        [Column("url")]
        [StringLength(255)]
        public string? Url { get; set; }
        
        [Column("account_no")]
        [StringLength(100)]
        public string? AccountNo { get; set; }
        
        [Column("password")]
        public string? Password { get; set; }
        
        [Column("employee_id")]
        public int? EmployeeId { get; set; }
        
        [Column("accounting_source")]
        public string? AccountingSource { get; set; }
        
        [Column("status")]
        public int Status { get; set; } = 1;
        
        [Column("link_side")]
        public string? LinkSide { get; set; }
        
        [Column("alert_customer_accounts")]
        public string? AlertCustomerAccounts { get; set; }
        
        [Column("alert_mobile")]
        [StringLength(50)]
        public string? AlertMobile { get; set; }
        
        [Column("min_pay_all_networks")]
        public decimal? MinPayAllNetworks { get; set; }
        
        [Column("max_pay_all_networks")]
        public decimal? MaxPayAllNetworks { get; set; }
        
        [Column("stop_if_over_balance")]
        public int StopIfOverBalance { get; set; } = 0;
        
        [Column("landline_prefixes")]
        public string? LandlinePrefixes { get; set; }
        
        [Column("queue_no")]
        [StringLength(50)]
        public string? QueueNo { get; set; }
        
        [Column("min_alert")]
        public decimal? MinAlert { get; set; }
        
        [Column("min_stop")]
        public decimal? MinStop { get; set; }
        
        [Column("cancel_threshold")]
        public int? CancelThreshold { get; set; }
        
        [Column("pending_threshold")]
        public int? PendingThreshold { get; set; }
        
        [Column("retry_minutes")]
        public int? RetryMinutes { get; set; }
        
        [Column("query_date")]
        public DateTime? QueryDate { get; set; }
        
        public System.Collections.Generic.ICollection<SystemConnectionNetwork> Networks { get; set; } = new System.Collections.Generic.List<SystemConnectionNetwork>();
    }
}
