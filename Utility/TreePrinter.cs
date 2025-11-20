using System.Collections.Generic;
using CategoryTreeComparison.Models;

namespace CategoryTreeComparison.Utility
{
    public static class TreePrinter
    {
        public static void PrintTree(IEnumerable<Category> roots, int level = 0)
        {
            foreach (var category in roots)
            {
                System.Console.WriteLine(new string('-', level * 2) + category.Name);
                if (category.Children.Count > 0)
                {
                    PrintTree(category.Children, level + 1);
                }
            }
        }
    }
}
