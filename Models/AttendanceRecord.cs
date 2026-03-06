using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("attendance_records")]
    public class AttendanceRecord
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("employee_name")]
        public string EmployeeName { get; set; }

        [Column("period")]
        public string Period { get; set; }

        [Column("work_hours")]
        public string WorkHours { get; set; }

        [Column("imposed_hours")]
        public decimal? ImposedHours { get; set; }

        [Column("absent_hours")]
        public decimal? AbsentHours { get; set; }

        [Column("date")]
        public DateTime? Date { get; set; }

        [Column("check_in")]
        public string CheckIn { get; set; }

        [Column("check_out")]
        public string CheckOut { get; set; }

        [Column("device_no")]
        public string DeviceNo { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
