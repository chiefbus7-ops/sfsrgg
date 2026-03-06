-- SQL Script to add sequence column to discount_vouchers table
-- Run this script directly on your PostgreSQL database

-- Check if column exists first, then add it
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
        
        RAISE NOTICE 'Column sequence added successfully to discount_vouchers table';
    ELSE
        RAISE NOTICE 'Column sequence already exists in discount_vouchers table';
    END IF;
END $$;
