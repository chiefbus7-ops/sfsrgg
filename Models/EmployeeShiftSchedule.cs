using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Glory77.Models
{
    [Table("employee_shift_schedules")]
    public class EmployeeShiftSchedule
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("employee_id")]
        public int EmployeeId { get; set; }

        [Column("monthly_salary")]
        public decimal? MonthlySalary { get; set; }

        [Column("sat_shifts")]
        public string SatShifts { get; set; }

        [Column("sun_shifts")]
        public string SunShifts { get; set; }

        [Column("mon_shifts")]
        public string MonShifts { get; set; }

        [Column("tue_shifts")]
        public string TueShifts { get; set; }

        [Column("wed_shifts")]
        public string WedShifts { get; set; }

        [Column("thu_shifts")]
        public string ThuShifts { get; set; }

        [Column("fri_shifts")]
        public string FriShifts { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updated_at")]
        public DateTime? UpdatedAt { get; set; }
    }
}
