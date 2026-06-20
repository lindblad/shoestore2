PRAGMA foreign_keys = ON;

CREATE TABLE Role (
    RoleID   INTEGER PRIMARY KEY AUTOINCREMENT,
    RoleName TEXT NOT NULL UNIQUE
);

CREATE TABLE "User" (
    UserID     INTEGER PRIMARY KEY AUTOINCREMENT,
    LastName   TEXT NOT NULL,
    FirstName  TEXT NOT NULL,
    MiddleName TEXT,
    Login      TEXT NOT NULL UNIQUE,
    Password   TEXT NOT NULL,
    RoleID     INTEGER NOT NULL,
    FOREIGN KEY (RoleID) REFERENCES Role (RoleID)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE Category (
    CategoryID   INTEGER PRIMARY KEY AUTOINCREMENT,
    CategoryName TEXT NOT NULL UNIQUE
);

CREATE TABLE Manufacturer (
    ManufacturerID   INTEGER PRIMARY KEY AUTOINCREMENT,
    ManufacturerName TEXT NOT NULL UNIQUE
);

CREATE TABLE Supplier (
    SupplierID   INTEGER PRIMARY KEY AUTOINCREMENT,
    SupplierName TEXT NOT NULL UNIQUE
);

CREATE TABLE Unit (
    UnitID   INTEGER PRIMARY KEY AUTOINCREMENT,
    UnitName TEXT NOT NULL UNIQUE
);

CREATE TABLE Product (
    ProductID      INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductName    TEXT    NOT NULL,
    CategoryID     INTEGER NOT NULL,
    Description    TEXT,
    ManufacturerID INTEGER NOT NULL,
    SupplierID     INTEGER NOT NULL,
    Price          REAL    NOT NULL CHECK (Price >= 0),
    UnitID         INTEGER NOT NULL,
    StockQuantity  INTEGER NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    Discount       REAL    NOT NULL DEFAULT 0 CHECK (Discount >= 0 AND Discount <= 100),
    ImagePath      TEXT,
    FOREIGN KEY (CategoryID)     REFERENCES Category     (CategoryID)     ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (ManufacturerID) REFERENCES Manufacturer (ManufacturerID) ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (SupplierID)     REFERENCES Supplier     (SupplierID)     ON UPDATE CASCADE ON DELETE RESTRICT,
    FOREIGN KEY (UnitID)         REFERENCES Unit         (UnitID)         ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE CustomerOrder (
    OrderID   INTEGER PRIMARY KEY AUTOINCREMENT,
    OrderDate TEXT    NOT NULL,
    UserID    INTEGER NOT NULL,
    Status    TEXT    NOT NULL DEFAULT 'Новый',
    FOREIGN KEY (UserID) REFERENCES "User" (UserID)
        ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE TABLE OrderItem (
    OrderID   INTEGER NOT NULL,
    ProductID INTEGER NOT NULL,
    Quantity  INTEGER NOT NULL CHECK (Quantity > 0),
    PRIMARY KEY (OrderID, ProductID),
    FOREIGN KEY (OrderID)   REFERENCES CustomerOrder (OrderID)   ON UPDATE CASCADE ON DELETE CASCADE,
    FOREIGN KEY (ProductID) REFERENCES Product       (ProductID) ON UPDATE CASCADE ON DELETE RESTRICT
);

CREATE INDEX IX_Product_SupplierID    ON Product (SupplierID);
CREATE INDEX IX_Product_CategoryID    ON Product (CategoryID);
CREATE INDEX IX_Product_StockQuantity ON Product (StockQuantity);
CREATE INDEX IX_OrderItem_ProductID   ON OrderItem (ProductID);
