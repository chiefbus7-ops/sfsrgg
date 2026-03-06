-- Create table for Numbers Cards page
CREATE TABLE IF NOT EXISTS numbers_cards (
    id              SERIAL PRIMARY KEY,
    card_or_number  VARCHAR(500) NOT NULL,
    service         VARCHAR(200) NOT NULL,
    category        VARCHAR(200) NOT NULL,
    price           DECIMAL(18,2),
    sale_status     VARCHAR(50),
    customer        VARCHAR(200),
    added_at        TIMESTAMPTZ,
    prepared_at     TIMESTAMPTZ,
    group_id        VARCHAR(100),
    serial_from     VARCHAR(200),
    serial_to       VARCHAR(200),
    created_at      TIMESTAMPTZ NOT NULL DEFAULT NOW(),
    updated_at      TIMESTAMPTZ
);

CREATE INDEX IF NOT EXISTS ix_numbers_cards_service ON numbers_cards(service);
CREATE INDEX IF NOT EXISTS ix_numbers_cards_category ON numbers_cards(category);
CREATE INDEX IF NOT EXISTS ix_numbers_cards_sale_status ON numbers_cards(sale_status);
