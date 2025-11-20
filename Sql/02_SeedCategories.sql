INSERT INTO dbo.Categories (Name, ParentId) VALUES
('Electronics', NULL),      -- 1
('Clothing',    NULL),      -- 2
('Home & Garden', NULL);    -- 3

-- Level 2
INSERT INTO dbo.Categories (Name, ParentId) VALUES
('Mobiles', 1),             -- 4
('Laptops', 1),             -- 5
('Men', 2),                 -- 6
('Women', 2),               -- 7
('Kitchen', 3),             -- 8
('Furniture', 3);           -- 9

-- Level 3
INSERT INTO dbo.Categories (Name, ParentId) VALUES
('Android', 4),             -- 10
('iOS', 4),                 -- 11
('Gaming Laptops', 5),      -- 12
('Ultrabooks', 5),          -- 13
('Shirts', 6),              -- 14
('Shoes', 6),               -- 15
('Dresses', 7),             -- 16
('Heels', 7);               -- 17

-- Level 4
INSERT INTO dbo.Categories (Name, ParentId) VALUES
('Samsung', 10),
('Pixel',   10),
('iPhone 15', 11),
('iPhone 14', 11),
('Office Chairs', 9),
('Sofas',        9);
