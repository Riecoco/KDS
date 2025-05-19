namespace Chapeau.Models
{
    public class MenuItemCardViewModel
    {
      
        public MenuItemCardViewModel(int? selectedCardID, Category? selectedCategory, List<MenuItemCardViewModel> menuItems)
        {
            SelectedCardID = selectedCardID;
            SelectedCategory = selectedCategory;
            MenuItems = menuItems;
        }

        public MenuItemCardViewModel(int itemID, string name, int stock, Category category, Serving_Type servingType, decimal price, int cardID, Cards card)
        {
            ItemID = itemID;
            Name = name;
            Stock = stock;
            Category = category;
            ServingType = servingType;
            Price = price;
            CardID = cardID;
            Card = card;
           
        }

        public int ItemID { get; set; }
        public string Name { get; set; }
        public int Stock { get; set; }
        public Category Category { get; set; }
        public Serving_Type ServingType { get; set; }
        public decimal Price { get; set; }
        public int CardID { get; set; }
        public Cards Card { get; set; }

       
        public int? SelectedCardID { get; set; }
        public Category? SelectedCategory { get; set; }
        public List<MenuItemCardViewModel> MenuItems { get; set; } = new();

        public MenuItemModel CurrentAmount { get; set; }

        
        public bool IsStock( int stock)
        {

            if (stock == 10)
            {
                throw new Exception("Stock is exactly 10, is low.");
            }
            if (CurrentAmount.Stock <= 10)
            {
                throw new Exception("Stock is low.");
            }
            return true;
        }

       
    }
}
