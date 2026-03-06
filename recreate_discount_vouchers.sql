-- Drop the discount_vouchers table and its dependent objects
DROP TABLE IF EXISTS discount_voucher_details CASCADE;
DROP TABLE IF EXISTS discount_vouchers CASCADE;

-- Create the discount_vouchers table with the correct structure
CREATE TABLE discount_vouchers (
    id SERIAL PRIMARY KEY,
    voucher_number VARCHAR(50) NOT NULL,
    voucher_date TIMESTAMP WITH TIME ZONE NOT NULL,
    voucher_type VARCHAR(50) NOT NULL,
    sequence INTEGER NOT NULL DEFAULT 1,
    account VARCHAR(150),
    amount DECIMAL(18,2) NOT NULL,
    reference VARCHAR(100),
    statement TEXT,
    created_by VARCHAR(100),
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Create the discount_voucher_details table for voucher entries
CREATE TABLE discount_voucher_details (
    id SERIAL PRIMARY KEY,
    discount_voucher_id INTEGER NOT NULL REFERENCES discount_vouchers(id) ON DELETE CASCADE,
    account_id INTEGER NOT NULL,
    debit DECIMAL(18,2) NOT NULL DEFAULT 0,
    credit DECIMAL(18,2) NOT NULL DEFAULT 0,
    currency VARCHAR(10) NOT NULL,
    statement TEXT,
    created_at TIMESTAMP WITH TIME ZONE NOT NULL DEFAULT CURRENT_TIMESTAMP
);

-- Create indexes for better performance
CREATE INDEX idx_discount_vouchers_voucher_number ON discount_vouchers(voucher_number);
CREATE INDEX idx_discount_vouchers_voucher_date ON discount_vouchers(voucher_date);
CREATE INDEX idx_discount_vouchers_details_voucher_id ON discount_voucher_details(discount_voucher_id);