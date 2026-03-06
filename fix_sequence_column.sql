-- SQL Script to fix missing sequence column in discount_vouchers table
-- Run this script on your PostgreSQL database if the column doesn't exist

-- Check if column exists first
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 
        FROM information_schema.columns 
        WHERE table_name = 'discount_vouchers' 
        AND column_name = 'sequence'
    ) THEN
        -- Add the sequence column
        ALTER TABLE discount_vouchers 
        ADD COLUMN sequence INTEGER NOT NULL DEFAULT 0;
        
        RAISE NOTICE 'Column sequence added successfully';
    ELSE
        RAISE NOTICE 'Column sequence already exists';
    END IF;
END $$;
