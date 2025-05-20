namespace Chapeau.Models
{
    public class CardModel
    {
        public CardModel(int cardId, Cards card)
        {
            CardId = cardId;
            Card = card;
        }

        public int CardId { get; set; }
        public Cards Card { get; set; }
    }
    public enum Cards
    {
        Lunch = 1,
        Dinner = 2,
        Drink = 3

    }
}
