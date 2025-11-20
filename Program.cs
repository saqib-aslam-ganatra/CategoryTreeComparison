using System;
using CategoryTreeComparison.Data;
using CategoryTreeComparison.Ef;
using CategoryTreeComparison.Sp;
using CategoryTreeComparison.Utility;

namespace CategoryTreeComparison
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Category Tree Performance Comparison ===");
            Console.WriteLine();

            using var db = new AppDbContext();

            // Ensure DB + seed data (optional for recruiter, makes project runnable)
            SeedData.EnsureSeedData(db);

            Console.WriteLine("Database & sample data ready.");
            Console.WriteLine();

            // EF + LINQ
            var (efRoots, efMs) = EfCategoryTreeBuilder.BuildTree(db);
            Console.WriteLine($"EF + LINQ time: {efMs} ms");
            TreePrinter.PrintTree(efRoots);
            Console.WriteLine();

            // Stored procedure
            var (spRoots, spMs) = SpCategoryTreeBuilder.BuildTree(AppDbContext.DefaultConnectionString);
            Console.WriteLine($"Stored procedure time: {spMs} ms");
            TreePrinter.PrintTree(spRoots);
            Console.WriteLine();

            // Task 2: Base64Url -> Guid converter demo
            Console.WriteLine("=== Base64Url to Guid converter demo ===");
            var originalGuid = Guid.NewGuid();
            Console.WriteLine($"Original Guid: {originalGuid}");

            // Encode to Base64Url (for demo only, not allocation-free)
            string base64 = Convert.ToBase64String(originalGuid.ToByteArray())
                .TrimEnd('=').Replace('+', '-').Replace('/', '_');

            Console.WriteLine($"Base64Url: {base64}");

            if (Base64UrlGuidConverter.TryParseBase64UrlToGuid(base64.AsSpan(), out var parsedGuid))
            {
                Console.WriteLine($"Parsed Guid : {parsedGuid}");
            }
            else
            {
                Console.WriteLine("Failed to parse Base64Url GUID.");
            }

            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
