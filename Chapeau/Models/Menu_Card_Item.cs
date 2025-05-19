namespace Chapeau.Models
{
    public class Menu_Card_Item
    {
        public Menu_Card_Item(int itemID, int cardID, int menuOrder)
        {
            ItemID = itemID;
            CardID = cardID;
            MenuOrder = menuOrder;
        }


        public int ItemID { get; set; }
        public int CardID { get; set; }
        public int MenuOrder { get; set; }

        public MenuItemModel? Item { get; set; }
        public CardModel? Card { get; set; }


    }
}
