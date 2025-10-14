
DROP TABLE IF EXISTS Payment;
DROP TABLE IF EXISTS OrderItem;
DROP TABLE IF EXISTS [Order];
DROP TABLE IF EXISTS Product;
DROP TABLE IF EXISTS Customer;

CREATE TABLE IF NOT EXISTS Customer (
    CustomerId     INTEGER PRIMARY KEY AUTOINCREMENT,
    FullName       TEXT NOT NULL,
    Age            INTEGER,
    Phone          TEXT,
    Email          TEXT UNIQUE NOT NULL,
    City           TEXT,
    Address        TEXT,
    RegisteredAt   TEXT NOT NULL,
    Password       TEXT NOT NULL
);

CREATE TABLE IF NOT EXISTS Product (
    ProductId   INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL,
    PriceCents  INTEGER NOT NULL,
    Stock       INTEGER NOT NULL,
    Description TEXT
);

CREATE TABLE IF NOT EXISTS [Order] (
    OrderId     INTEGER PRIMARY KEY AUTOINCREMENT,
    CustomerId  INTEGER NOT NULL,
    PlacedAt    TEXT NOT NULL,
    Status      TEXT NOT NULL,
    FOREIGN KEY(CustomerId) REFERENCES Customer(CustomerId)
);

CREATE TABLE IF NOT EXISTS OrderItem (
    OrderItemId   INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId       INTEGER NOT NULL,
    ProductId     INTEGER NOT NULL,
    Quantity      INTEGER NOT NULL,
    UnitPriceCents INTEGER NOT NULL,
    FOREIGN KEY(OrderId) REFERENCES [Order](OrderId),
    FOREIGN KEY(ProductId) REFERENCES Product(ProductId)
);

CREATE TABLE IF NOT EXISTS Payment (
    PaymentId   INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderId     INTEGER NOT NULL,
    PaidAt      TEXT NOT NULL,
    AmountCents INTEGER NOT NULL,
    Method      TEXT NOT NULL,
    BillNo      TEXT NOT NULL,
    FOREIGN KEY(OrderId) REFERENCES [Order](OrderId)
);

INSERT INTO Customer (FullName, Age, Phone, Email, City, Address, RegisteredAt, Password)
VALUES ('Alice Chen', 25, '0211234567', 'alice@example.com', 'Auckland', 'Queen St 123', datetime('now'), '123456');

INSERT INTO Customer (FullName, Age, Phone, Email, City, Address, RegisteredAt, Password)
VALUES ('Bob Li', 30, '0229876543', 'bob@example.com', 'Wellington', 'Cuba St 88', datetime('now'), 'password');

INSERT INTO Product (Name, PriceCents, Stock, Description)
VALUES ('Pizza Margherita', 1500, 10, 'Classic pizza with tomato and mozzarella');

INSERT INTO Product (Name, PriceCents, Stock, Description)
VALUES ('Pasta Carbonara', 2000, 8, 'Creamy pasta with bacon and cheese');

INSERT INTO Product (Name, PriceCents, Stock, Description)
VALUES ('Tiramisu', 800, 15, 'Italian dessert with coffee and mascarpone');
