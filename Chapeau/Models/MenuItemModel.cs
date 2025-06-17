using System.ComponentModel;
using Chapeau.Enums;

namespace Chapeau.Models
{
    public class MenuItemModel
    {
        public MenuItemModel(int itemID, string name, int stock, decimal price, Category category, Serving_Type servingType, int isAlcoholic)
        {
            ItemID = itemID;
            Name = name;
            Stock = stock;
            Category = category;
            ServingType = servingType;
            Price = price;
            IsAlcoholic = isAlcoholic;
        }

        public string Name { get; set; }
        public int ItemID { get; set; }
        public int Stock { get; set; }
        public Category Category { get; set; }
        public Serving_Type ServingType { get; set; }
        public decimal Price { get; set; }
        public int IsAlcoholic { get; set; }
    }
}
