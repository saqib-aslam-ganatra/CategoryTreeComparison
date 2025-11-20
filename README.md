# CategoryTreeComparison

Console application for comparing performance between:

1. Entity Framework Core + LINQ category tree building.
2. T-SQL stored procedure category tree building.

It also includes:

- Sample seed data (SQL + C# seeder).
- A memory-allocation free Base64Url string → Guid converter (Task 2).
- A simple category tree diagram image.

---

## 1. Requirements

- .NET 8 SDK
- SQL Server (local or remote)
- Git

---

## 2. Setup

### 2.1. Database

1. Create a database:

```sql
CREATE DATABASE CategoryTreeDb;
```

2. Run the SQL scripts in order against `CategoryTreeDb`:

- `Sql/01_CreateCategoriesTable.sql`
- `Sql/02_SeedCategories.sql`
- `Sql/03_CreateGetCategoryTreeProc.sql`

3. Adjust the connection string if needed.

By default it uses:

```csharp
public const string DefaultConnectionString =
    ""Server=.;Database=CategoryTreeDb;Trusted_Connection=True;TrustServerCertificate=True;"";
```

Update `AppDbContext.DefaultConnectionString` if your SQL instance is different.

### 2.2. Restore & Build

From the `CategoryTreeComparison` folder:

```bash
dotnet restore
dotnet build
```

### 2.3. Run

```bash
dotnet run
```

You will see:

- Execution time for EF + LINQ.
- Execution time for stored procedure.
- Printed category tree for each.
- A demo of the Base64Url → Guid converter.

---

## 3. Project Structure

```text
CategoryTreeComparison/
│
├── CategoryTreeComparison.csproj
├── Program.cs
├── README.md
│
├── Models/
│   └── Category.cs
│
├── Data/
│   ├── AppDbContext.cs
│   └── SeedData.cs
│
├── Ef/
│   └── EfCategoryTreeBuilder.cs
│
├── Sp/
│   └── SpCategoryTreeBuilder.cs
│
├── Utility/
│   ├── TreePrinter.cs
│   └── Base64UrlGuidConverter.cs
│
├── Sql/
│   ├── 01_CreateCategoriesTable.sql
│   ├── 02_SeedCategories.sql
│   └── 03_CreateGetCategoryTreeProc.sql
│
└── diagram/
    └── CategoryTreeDiagram.png
```

---

## 4. How the Comparison Works

### EF + LINQ

- Loads all `Categories` with `AsNoTracking()`.
- Builds the tree in memory using a dictionary lookup.
- Measures elapsed time with `Stopwatch`.
- Prints the tree to the console.

Pros:

- Pure C#, easy to test.
- No stored procedures required.
- Logic lives in the application layer.

Cons:

- More data over the wire for large tables.
- All rows must be loaded into memory.
- SQL Server cannot optimize the hierarchical logic.

### Stored Procedure

- `GetCategoryTree` uses a recursive CTE inside SQL Server.
- Only a single round trip from app → DB.
- The app only converts the flat list into a tree (cheap).
- Execution time measured in the same way.

Pros:

- SQL Server is very good at hierarchical queries.
- Less network overhead.
- Usually faster on large, deep category trees.

Cons:

- Logic partly in SQL, partly in C#.
- Harder to unit test.
- Changes require DB deployment (stored procedure updates).

### Which One Would I Prefer?

For small to medium category trees, I would prefer EF + LINQ because:

- Cleaner code.
- Easier to maintain.
- No DB-coupled business logic.

For large, deep hierarchies (e.g., thousands of categories, multiple levels), I would prefer the stored procedure approach because:

- Better performance at scale.
- Less network traffic.
- SQL Server can optimize the recursive CTE.

In a real project, I would:

- Start with EF + LINQ (simpler).
- Add a stored procedure only if I see real performance issues under load.

---

## 5. Base64Url → Guid Converter (Task 2)

File: `Utility/Base64UrlGuidConverter.cs`

Key points:

- No managed allocations (uses `stackalloc` + `Span<T>`).
- Accepts Base64Url-encoded GUID string (length 22 or 24).
- Converts `'-'` → `'+'` and `'_'` → `'/'`, adds padding, then uses `Convert.TryFromBase64Chars`.
- Builds a `Guid` directly from a 16-byte stack-allocated buffer.

Usage example (see `Program.cs`):

```csharp
if (Base64UrlGuidConverter.TryParseBase64UrlToGuid(base64.AsSpan(), out var parsedGuid))
{
    Console.WriteLine($""Parsed Guid: {parsedGuid}"");
}
```

This satisfies the requirement of a memory-allocation free Base64Url string to Guid converter.

---

## 6. Diagram

A simple tree diagram is included in `diagram/CategoryTreeDiagram.png` to visualize the 4-level hierarchy used in the sample data.

You can embed it in your GitHub README or share it separately with the recruiter.

---

## 7. Tutorial

1. Explanation
   - How each approach works.
      --EF + LINQ
        I use AppDbContext with a DbSet<Category>. I load all rows with AsNoTracking() into memory:
           ```var categories = db.Categories.AsNoTracking().ToList();```
        Then I build a dictionary Id -> Category and wire up the tree in C#:
         ``` var lookup = categories.ToDictionary(c => c.Id);
            var roots = new List<Category>();            
            foreach (var c in categories)
            {
                if (c.ParentId == null)
                    roots.Add(c);
                else
                    lookup[c.ParentId.Value].Children.Add(c);
            } ```
     
        I measure the time with Stopwatch and then print the tree to the console. So EF’s job is: get all categories in one query, and            the tree building happens in managed code.
     
2. Stored procedure
In SQL Server I have a stored procedure GetCategoryTree that uses a recursive CTE:
     
                ```;WITH CategoryCte AS
                (
                    SELECT Id, Name, ParentId, 0 AS Level
                    FROM Categories
                    WHERE ParentId IS NULL
                
                    UNION ALL
                
                    SELECT c.Id, c.Name, c.ParentId, cte.Level + 1
                    FROM Categories c
                    INNER JOIN CategoryCte cte ON c.ParentId = cte.Id
                )
                SELECT Id, Name, ParentId, Level
                FROM CategoryCte
                ORDER BY Level, ParentId, Name;```
   
In C# I call that proc with SqlConnection + SqlCommand, read the flat list, and then build the tree in exactly the same way (dictionary + attach children). I time it with Stopwatch as well, and print the tree. So here SQL Server does the hierarchical work and returns rows in a useful order, and C# only turns the flat list into a nested structure.

   - Why the stored procedure scales better.
   
     You can phrase it like this:
The stored procedure pushes more logic close to the data. The recursive CTE runs entirely inside SQL Server. For large tables and deep trees this matters: The DB engine can use its optimizer and indexes to handle the recursive query efficiently. There is a single round-trip from the app to the DB. EF + LINQ always brings the whole Categories table (or at least all queried rows) into the application process. That means: More data sent over the network. More memory pressure in the .NET process. With thousands of categories and many levels, the stored procedure approach tends to be faster and more stable under load, because SQL Server is designed to handle that type of set-based, recursive work. Short version we can say:
“For big, deep trees I prefer the stored procedure. SQL Server does the recursive work, uses indexes and the optimizer, and I only do a light in-memory transform in C#. That reduces network traffic and scales better.”
 
   - Why EF + LINQ is cleaner, and when you would still choose it.
     Why it’s cleaner:All the logic lives in C#:Strongly typed.Refactor-friendly.Easy to unit test.No split between “business logic in C#” and “hidden logic in SQL”.EF handles connection management and mapping, so the code is shorter and easier to read.When you’d still choose EF + LINQ:
Small to medium-sized category tables.When developer productivity and maintainability matter more than squeezing every last millisecond.

When the team is stronger in C# than in SQL, and you want most of the logic in one place.Early stages of a project: start with EF + LINQ because it’s simpler; only introduce a stored procedure if performance actually becomes a problem.A line you can use: “My default is EF + LINQ because it keeps the logic in C#, is easier to maintain, and is testable. If I hit real performance issues with big hierarchies, then I introduce the stored procedure as an optimization.”

   - How the Base64Url → Guid converter avoids allocations using spans and stackalloc.
     In your project, the converter:

    ''' public static bool TryParseBase64UrlToGuid(ReadOnlySpan<char> input, out Guid guid)
      {
        if (input.Length is not (22 or 24))
        {
            guid = default;
            return false;
        }

    Span<char> base64Chars = stackalloc char[24];

    int len = input.Length;
    for (int i = 0; i < len; i++)
    {
        char c = input[i];
        base64Chars[i] = c switch
        {
            '-' => '+',
            '_' => '/',
            _ => c
        };
    }

    for (int i = len; i < 24; i++)
    {
        base64Chars[i] = '=';
    }

    Span<byte> bytes = stackalloc byte[16];
    if (!Convert.TryFromBase64Chars(base64Chars, bytes, out int bytesWritten) || bytesWritten != 16)
    {
        guid = default;
        return false;
    }

    guid = new Guid(bytes);
    return true;
    } '''

    How it avoids allocations:

It takes a ReadOnlySpan<char> instead of a string, so it can work on existing buffers without creating a new string.
It uses stackalloc to allocate:
Span<char> base64Chars = stackalloc char[24];
Span<byte> bytes = stackalloc byte[16];
These live on the stack, not on the heap, so no GC allocations.
It normalizes the Base64Url characters (- and _) directly into that stack buffer.
It adds padding = in the same stack buffer.
Then it calls Convert.TryFromBase64Chars into the stack-allocated bytes span, and builds the Guid from that span.
So the only “allocation” you have is the Guid struct itself, which is value-type data. You avoid any intermediate heap strings or arrays, which is what the question is usually testing.
“The converter takes a ReadOnlySpan<char>, uses stackalloc for a 24-char buffer and a 16-byte buffer, normalizes the Base64Url in place, and uses Convert.TryFromBase64Chars into that span. That way we don’t allocate any extra strings or arrays on the heap.”
