CREATE OR ALTER PROCEDURE dbo.GetCategoryTree
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH CategoryCte AS
    (
        SELECT
            Id,
            Name,
            ParentId,
            0 AS Level
        FROM dbo.Categories
        WHERE ParentId IS NULL

        UNION ALL

        SELECT
            c.Id,
            c.Name,
            c.ParentId,
            cte.Level + 1
        FROM dbo.Categories c
        INNER JOIN CategoryCte cte ON c.ParentId = cte.Id
    )
    SELECT Id, Name, ParentId, Level
    FROM CategoryCte
    ORDER BY Level, ParentId, Name;
END;
