using System;
using System.IO;
using System.Linq;
using CategoryTreeComparison.Models;
using Microsoft.EntityFrameworkCore;

namespace CategoryTreeComparison.Data
{
    public static class SeedData
    {
        public static void EnsureSeedData(AppDbContext db)
        {
            db.Database.EnsureCreated();

            if (db.Categories.Any())
            {
                EnsureStoredProcedure(db);
                return;
            }

            // Sample 4-level tree
            var electronics = new Category { Name = "Electronics" };
            var mobiles = new Category { Name = "Mobiles", ParentId = null };
            var laptops = new Category { Name = "Laptops", ParentId = null };

            db.Categories.Add(electronics);
            db.SaveChanges();

            mobiles.ParentId = electronics.Id;
            laptops.ParentId = electronics.Id;
            db.Categories.AddRange(mobiles, laptops);
            db.SaveChanges();

            var android = new Category { Name = "Android", ParentId = mobiles.Id };
            var ios = new Category { Name = "iOS", ParentId = mobiles.Id };
            db.Categories.AddRange(android, ios);
            db.SaveChanges();

            var samsung = new Category { Name = "Samsung", ParentId = android.Id };
            var pixel = new Category { Name = "Pixel", ParentId = android.Id };
            var iphone = new Category { Name = "iPhone", ParentId = ios.Id };
            db.Categories.AddRange(samsung, pixel, iphone);
            db.SaveChanges();

            var clothing = new Category { Name = "Clothing" };
            db.Categories.Add(clothing);
            db.SaveChanges();

            var men = new Category { Name = "Men", ParentId = clothing.Id };
            var women = new Category { Name = "Women", ParentId = clothing.Id };
            db.Categories.AddRange(men, women);
            db.SaveChanges();

            var mensShirts = new Category { Name = "Shirts", ParentId = men.Id };
            var mensShoes = new Category { Name = "Shoes", ParentId = men.Id };
            var womensDresses = new Category { Name = "Dresses", ParentId = women.Id };
            db.Categories.AddRange(mensShirts, mensShoes, womensDresses);
            db.SaveChanges();

            EnsureStoredProcedure(db);
        }

        private static void EnsureStoredProcedure(AppDbContext db)
        {
            var scriptPath = Path.Combine(AppContext.BaseDirectory, "Sql", "03_CreateGetCategoryTreeProc.sql");
            if (!File.Exists(scriptPath))
            {
                return;
            }

            var script = File.ReadAllText(scriptPath);
            if (string.IsNullOrWhiteSpace(script))
            {
                return;
            }

            db.Database.ExecuteSqlRaw(script);
        }
    }
}
