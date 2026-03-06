-- Add period_hours and total_hours columns to leave_requests table
ALTER TABLE leave_requests 
ADD COLUMN IF NOT EXISTS period_hours VARCHAR(200),
ADD COLUMN IF NOT EXISTS total_hours DECIMAL(10,2);

-- Add comment to columns
COMMENT ON COLUMN leave_requests.period_hours IS 'صيغة الفترة والساعات مثل: 1=4,2=3';
COMMENT ON COLUMN leave_requests.total_hours IS 'إجمالي الساعات المرخصة';
