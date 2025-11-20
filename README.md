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

## 7. How to Use This for the Interview

1. Push this repository to your GitHub account.
2. Share the repository URL with the recruiter.
3. In the interview, explain:
   - How each approach works.
   - Why the stored procedure scales better.
   - Why EF + LINQ is cleaner and when you would still choose it.
   - How the Base64Url → Guid converter avoids allocations using spans and stackalloc.
