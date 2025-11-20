CREATE TABLE dbo.Categories
(
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(200) NOT NULL,
    ParentId INT NULL,
    CONSTRAINT FK_Categories_Parent
        FOREIGN KEY (ParentId) REFERENCES dbo.Categories(Id)
        ON DELETE NO ACTION
);
