PRAGMA foreign_keys = ON;

INSERT INTO Role (RoleID, RoleName) VALUES
    (1, 'Клиент'),
    (2, 'Менеджер'),
    (3, 'Администратор');

INSERT INTO "User" (UserID, LastName, FirstName, MiddleName, Login, Password, RoleID) VALUES
    (1, 'Иванов',   'Иван',   'Иванович',   'admin',   'admin',   3),
    (2, 'Петрова',  'Мария',  'Сергеевна',  'manager', 'manager', 2),
    (3, 'Сидоров',  'Пётр',   'Николаевич', 'client',  'client',  1),
    (4, 'Кузьмина', 'Анна',   'Олеговна',   'anna',    'anna123', 1);

INSERT INTO Category (CategoryID, CategoryName) VALUES
    (1, 'Кроссовки'), (2, 'Ботинки'), (3, 'Туфли'),
    (4, 'Сапоги'), (5, 'Сандалии'), (6, 'Кеды');

INSERT INTO Manufacturer (ManufacturerID, ManufacturerName) VALUES
    (1, 'Nike'), (2, 'Adidas'), (3, 'Ecco'),
    (4, 'Reebok'), (5, 'Salamander'), (6, 'Geox');

INSERT INTO Supplier (SupplierID, SupplierName) VALUES
    (1, 'ООО «ОбувьОпт»'), (2, 'ИП Кузнецов'),
    (3, 'ООО «ШузТрейд»'), (4, 'ООО «Сапожок»');

INSERT INTO Unit (UnitID, UnitName) VALUES
    (1, 'пара'), (2, 'шт.'), (3, 'упак.');

INSERT INTO Product
    (ProductID, ProductName, CategoryID, Description, ManufacturerID, SupplierID, Price, UnitID, StockQuantity, Discount, ImagePath) VALUES
    (1,  'Nike Air Max 90',        1, 'Классические кроссовки с амортизацией Air.',        1, 1,  9990.00, 1, 24,  0,  NULL),
    (2,  'Adidas Superstar',       6, 'Культовые кеды с резиновым мысом «ракушка».',       2, 1,  7490.00, 1, 12, 10,  NULL),
    (3,  'Ecco Soft 7',            2, 'Кожаные ботинки, мягкая стелька.',                  3, 3, 12990.00, 1,  0,  0,  NULL),
    (4,  'Reebok Classic Leather', 1, 'Кроссовки из натуральной кожи, унисекс.',           4, 2,  6490.50, 1, 30, 20,  NULL),
    (5,  'Salamander Boots',       4, 'Зимние сапоги на меху.',                            5, 4, 14990.00, 1,  8,  5,  NULL),
    (6,  'Geox Respira',           3, 'Дышащие туфли, технология Respira.',                6, 3, 11990.00, 1, 15,  0,  NULL),
    (7,  'Nike Pegasus 40',        1, 'Беговые кроссовки для асфальта.',                   1, 1, 10990.00, 1, 18, 25,  NULL),
    (8,  'Adidas Adilette',        5, 'Пляжные сандалии-слайдеры.',                        2, 2,  3990.00, 1,  0,  0,  NULL),
    (9,  'Ecco Туфли мужские',     3, 'Деловые туфли, дерби.',                             3, 3, 13490.00, 1,  9, 12,  NULL),
    (10, 'Reebok Nano X3',         1, 'Кроссовки для кроссфита.',                          4, 1,  8990.00, 1,  5,  0,  NULL),
    (11, 'Salamander Сапоги зим.', 4, 'Утеплённые сапоги, натуральная кожа.',              5, 4, 17990.00, 1,  6, 30,  NULL),
    (12, 'Geox Кеды городские',    6, 'Лёгкие повседневные кеды.',                         6, 2,  5990.00, 1, 22,  0,  NULL),
    (13, 'Nike Court Vision',      6, 'Кеды в стиле ретро-баскетбол.',                     1, 1,  7990.00, 1,  0,  8,  NULL),
    (14, 'Adidas Ботинки Terrex',  2, 'Трекинговые ботинки, мембрана.',                    2, 3,  9490.00, 1, 14, 18,  NULL),
    (15, 'Ecco Сандалии',          5, 'Кожаные сандалии с регулировкой.',                  3, 2,  6990.00, 1, 27,  7,  NULL),
    (16, 'Geox Туфли женские',     3, 'Туфли-лодочки на низком ходу.',                     6, 4, 10490.00, 1, 11,  0,  NULL);

INSERT INTO CustomerOrder (OrderID, OrderDate, UserID, Status) VALUES
    (1, '2026-06-10', 3, 'Выполнен'),
    (2, '2026-06-15', 4, 'Новый');

INSERT INTO OrderItem (OrderID, ProductID, Quantity) VALUES
    (1, 1, 2),
    (1, 4, 1),
    (2, 7, 1);
