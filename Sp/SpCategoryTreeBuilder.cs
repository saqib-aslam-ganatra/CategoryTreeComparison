using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using CategoryTreeComparison.Models;
using Microsoft.Data.SqlClient;

namespace CategoryTreeComparison.Sp
{
    public static class SpCategoryTreeBuilder
    {
        public static (List<Category> Roots, long ElapsedMs) BuildTree(string connectionString)
        {
            var stopwatch = Stopwatch.StartNew();
            var flatList = new List<Category>();

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand("GetCategoryTree", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                conn.Open();

                using var reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    var category = new Category
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        ParentId = reader.IsDBNull(reader.GetOrdinal("ParentId"))
                            ? (int?)null
                            : reader.GetInt32(reader.GetOrdinal("ParentId"))
                    };
                    flatList.Add(category);
                }
            }

            var lookup = new Dictionary<int, Category>();
            foreach (var c in flatList)
            {
                lookup[c.Id] = c;
            }

            var roots = new List<Category>();
            foreach (var c in flatList)
            {
                if (c.ParentId == null)
                {
                    roots.Add(c);
                }
                else if (lookup.TryGetValue(c.ParentId.Value, out var parent))
                {
                    parent.Children.Add(c);
                }
            }

            stopwatch.Stop();
            return (roots, stopwatch.ElapsedMilliseconds);
        }
    }
}
