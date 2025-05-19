using System.ComponentModel;

namespace Chapeau.Models
{
    public class MenuItemModel
    {
        public MenuItemModel(string name, int itemID, int stock, Category category, int servingType, decimal price, int isAlcoholic)
        {
            Name = name;
            ItemID = itemID;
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
        public int ServingType { get; set; }
        public decimal Price { get; set; }
        public int IsAlcoholic { get; set; }



    }

    public enum Category
    {
        Soft = 0,
        Coffee_or_Tea =1,
        Spirit= 2,
        Wines = 3,
        Beers = 4,
        Entremet = 5,
        Dessert = 6,
        Main = 7,
        Starter = 8
    }
}
