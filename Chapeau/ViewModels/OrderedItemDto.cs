using System.Text.Json.Serialization;

namespace Chapeau.ViewModels
{
    public class OrderedItemDto
    {
        [JsonPropertyName("itemId")]
        public int ItemId { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("price")]
        public decimal Price { get; set; }  // mejor decimal para precios

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("note")]
        public string Note { get; set; } = "";
    }
}
