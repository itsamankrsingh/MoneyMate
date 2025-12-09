-- Create table for categories
CREATE TABLE IF NOT EXISTS categories (
    id   SERIAL PRIMARY KEY, -- Auto-increment integer primary key
    name VARCHAR(100) NOT NULL, -- Category name, required, max 100 chars
    type INTEGER NOT NULL -- 1 = Income, 2 = Expense
);


-- Create table for transactions
CREATE TABLE IF NOT EXISTS transactions (
    id           UUID PRIMARY KEY,                 -- Matches Guid in C#
    title        VARCHAR(200) NOT NULL,            -- Short description
    amount       DECIMAL(18,2) NOT NULL,           -- Money value with 2 decimal places
    date         DATE NOT NULL,                    -- Just the date part (no time)
    type         INTEGER NOT NULL,                 -- 1 = Income, 2 = Expense
    category_id  INTEGER NOT NULL,                 -- FK to categories.id
    notes        TEXT,                             -- Optional notes
    created_at   TIMESTAMP WITHOUT TIME ZONE NOT NULL,  -- When record created

    CONSTRAINT fk_transactions_category
        FOREIGN KEY (category_id)
        REFERENCES categories(id)
        ON DELETE RESTRICT
);
