using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Inspinia.Models
{
    [Table("leave_requests")]
    public class LeaveRequest
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("employee_id")]
        public long EmployeeId { get; set; }

        [StringLength(200)]
        [Column("employee_name")]
        public string EmployeeName { get; set; }

        [Required]
        [Column("leave_type")]
        [StringLength(50)]
        public string LeaveType { get; set; }

        [Required]
        [Column("start_date")]
        public DateTime StartDate { get; set; }

        [Required]
        [Column("end_date")]
        public DateTime EndDate { get; set; }

        [Column("days_count")]
        public int DaysCount { get; set; }

        [Column("period_hours")]
        [StringLength(200)]
        public string PeriodHours { get; set; } // Format: 1=4,2=3

        [Column("total_hours")]
        public decimal? TotalHours { get; set; }

        [Column("reason")]
        public string Reason { get; set; }

        [Column("status")]
        [StringLength(20)]
        public string Status { get; set; } = "pending"; // pending, approved, rejected

        [Column("approved_by")]
        [StringLength(100)]
        public string ApprovedBy { get; set; }

        [Column("approval_date")]
        public DateTime? ApprovalDate { get; set; }

        [Column("rejection_reason")]
        public string RejectionReason { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("created_by")]
        [StringLength(100)]
        public string CreatedBy { get; set; }

        [Column("notes")]
        public string Notes { get; set; }
    }
}
