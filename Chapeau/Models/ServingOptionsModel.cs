namespace Chapeau.Models
{
    public class ServingOptionsModel
    {
        public ServingOptionsModel(int servtypeId, Serving_Type servingType, int card)
        {
            ServtypeId = servtypeId;
            ServingType = servingType;
            Card = card;
        }

        public int ServtypeId { get; set; }
        public Serving_Type ServingType { get; set; }
        public int Card { get; set; }

    }
    public enum Serving_Type
    {
        Glass,
        Bottle,
        None

    }
}
