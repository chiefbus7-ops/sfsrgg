-- Update leave_requests table schema
-- Add new columns if they don't exist

DO $$ 
BEGIN
    -- Add period_hours column
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'leave_requests' AND column_name = 'period_hours'
    ) THEN
        ALTER TABLE leave_requests ADD COLUMN period_hours VARCHAR(200);
        COMMENT ON COLUMN leave_requests.period_hours IS 'صيغة الفترة والساعات مثل: 1=4,2=3';
    END IF;

    -- Add total_hours column
    IF NOT EXISTS (
        SELECT 1 FROM information_schema.columns 
        WHERE table_name = 'leave_requests' AND column_name = 'total_hours'
    ) THEN
        ALTER TABLE leave_requests ADD COLUMN total_hours DECIMAL(10,2);
        COMMENT ON COLUMN leave_requests.total_hours IS 'إجمالي الساعات المرخصة';
    END IF;
END $$;

-- Display success message
SELECT 'Schema updated successfully!' AS status;
