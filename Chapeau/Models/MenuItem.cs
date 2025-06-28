using Chapeau.Enums;

namespace Chapeau.Models
{
    public class MenuItem
    {
        public int ItemID { get; set; }
        public string Name { get; set; }
        public int Stock { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
        public Serving_Type ServingType { get; set; }
        public int IsAlcoholic { get; set; }
        public Cards Card { get; set; }
        public decimal VatRate { get; set; }

        public MenuItem() { }

        //full menu item
        public MenuItem(int itemID, string name, int stock, decimal price, Category category, Serving_Type servingType, int isAlcoholic, Cards card, decimal vatRate)
        {
            ItemID = itemID;
            Name = name;
            Stock = stock;
            Price = price;
            Category = category;
            ServingType = servingType;
            IsAlcoholic = isAlcoholic;
            Card = card;
            VatRate = vatRate;
        }

        //simplified menu item
        public MenuItem(string name, decimal price, decimal vatRate, Category category, Cards card)
        {
            Name = name;
            Price = price;
            VatRate = vatRate;
            Category = category;
            Card = card;
        }
    }
}
