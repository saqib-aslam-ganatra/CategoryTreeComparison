using System.Collections.Generic;

namespace CategoryTreeComparison.Models
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int? ParentId { get; set; }

        public List<Category> Children { get; set; } = new();
    }
}
