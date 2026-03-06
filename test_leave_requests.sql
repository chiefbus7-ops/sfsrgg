-- Test script for leave_requests table

-- 1. Check if table exists
SELECT 'Table exists: ' || EXISTS (
    SELECT 1 FROM information_schema.tables 
    WHERE table_name = 'leave_requests'
)::text AS status;

-- 2. Check table structure
SELECT column_name, data_type, is_nullable, column_default
FROM information_schema.columns
WHERE table_name = 'leave_requests'
ORDER BY ordinal_position;

-- 3. Check indexes
SELECT indexname, indexdef
FROM pg_indexes
WHERE tablename = 'leave_requests';

-- 4. Insert test record
INSERT INTO leave_requests (
    employee_id, 
    employee_name, 
    leave_type, 
    start_date, 
    end_date, 
    period_hours, 
    total_hours,
    created_at,
    created_by
) VALUES (
    1,
    'موظف تجريبي',
    'ترخيص غياب',
    NOW(),
    NOW(),
    '1=4,2=3',
    7.0,
    NOW(),
    'system'
) RETURNING id, employee_name, period_hours, total_hours;

-- 5. Select all records
SELECT id, employee_name, period_hours, total_hours, created_at
FROM leave_requests
ORDER BY id DESC
LIMIT 5;

-- 6. Count records
SELECT COUNT(*) as total_records FROM leave_requests;
