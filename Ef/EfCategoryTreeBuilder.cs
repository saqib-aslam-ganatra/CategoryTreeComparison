using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using CategoryTreeComparison.Data;
using CategoryTreeComparison.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoryTreeComparison.Ef
{
    public static class EfCategoryTreeBuilder
    {
        public static (List<Category> Roots, long ElapsedMs) BuildTree(AppDbContext db)
        {
            var stopwatch = Stopwatch.StartNew();

            var categories = db.Categories.AsNoTracking().ToList();

            var lookup = categories.ToDictionary(c => c.Id);
            var roots = new List<Category>();

            foreach (var category in categories)
            {
                if (category.ParentId == null)
                {
                    roots.Add(category);
                }
                else if (lookup.TryGetValue(category.ParentId.Value, out var parent))
                {
                    parent.Children.Add(category);
                }
            }

            stopwatch.Stop();
            return (roots, stopwatch.ElapsedMilliseconds);
        }
    }
}
