-- Apply AddLeaveRequestsTable Migration
-- This script creates the leave_requests table and related tables

-- Create attendance_records table
CREATE TABLE IF NOT EXISTS attendance_records (
    id SERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL,
    employee_name VARCHAR(200),
    period VARCHAR(50),
    work_hours TEXT,
    imposed_hours NUMERIC(18,2),
    absent_hours NUMERIC(18,2),
    date TIMESTAMP WITH TIME ZONE,
    check_in VARCHAR(20),
    check_out VARCHAR(20),
    device_no VARCHAR(50),
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE
);

-- Create index for attendance_records
CREATE INDEX IF NOT EXISTS ix_attendance_emp_date ON attendance_records(employee_id, date);

-- Create employee_shift_schedules table
CREATE TABLE IF NOT EXISTS employee_shift_schedules (
    id SERIAL PRIMARY KEY,
    employee_id INTEGER NOT NULL,
    monthly_salary NUMERIC(18,2),
    sat_shifts TEXT,
    sun_shifts TEXT,
    mon_shifts TEXT,
    tue_shifts TEXT,
    wed_shifts TEXT,
    thu_shifts TEXT,
    fri_shifts TEXT,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    updated_at TIMESTAMP WITH TIME ZONE
);

-- Create index for employee_shift_schedules
CREATE INDEX IF NOT EXISTS ix_shift_employee_id ON employee_shift_schedules(employee_id);

-- Create leave_requests table
CREATE TABLE IF NOT EXISTS leave_requests (
    id SERIAL PRIMARY KEY,
    employee_id BIGINT NOT NULL,
    employee_name VARCHAR(200),
    leave_type VARCHAR(50) NOT NULL,
    start_date TIMESTAMP WITH TIME ZONE NOT NULL,
    end_date TIMESTAMP WITH TIME ZONE NOT NULL,
    days_count INTEGER NOT NULL DEFAULT 0,
    period_hours VARCHAR(200),
    total_hours NUMERIC(10,2),
    reason TEXT,
    status VARCHAR(20) DEFAULT 'pending',
    approved_by VARCHAR(100),
    approval_date TIMESTAMP WITH TIME ZONE,
    rejection_reason TEXT,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT NOW(),
    created_by VARCHAR(100),
    notes TEXT
);

-- Create indexes for leave_requests
CREATE INDEX IF NOT EXISTS idx_leave_requests_employee_id ON leave_requests(employee_id);
CREATE INDEX IF NOT EXISTS idx_leave_requests_status ON leave_requests(status);
CREATE INDEX IF NOT EXISTS idx_leave_requests_dates ON leave_requests(start_date, end_date);

-- Add comments
COMMENT ON TABLE leave_requests IS 'جدول تراخيص الغياب وطلبات الإجازات';
COMMENT ON COLUMN leave_requests.period_hours IS 'صيغة الفترة والساعات مثل: 1=4,2=3';
COMMENT ON COLUMN leave_requests.total_hours IS 'إجمالي الساعات المرخصة';

-- Insert migration record
INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
VALUES ('20260301001452_AddLeaveRequestsTable', '9.0.9')
ON CONFLICT ("MigrationId") DO NOTHING;

-- Display success message
SELECT 'Migration applied successfully! Tables created: attendance_records, employee_shift_schedules, leave_requests' AS status;
