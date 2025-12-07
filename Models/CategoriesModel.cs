using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class ItemModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string ?Price { get; set; }
        public string ?Image { get; set; }
    }

    public class CategoriesModel
    {
        public string? Id { get; set; }
        public string ?Name { get; set; }
        public List<ItemModel>? Items { get; set; } // Items کی لسٹ
    }
}