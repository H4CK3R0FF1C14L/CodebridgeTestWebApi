using System.Text.Json.Serialization;

namespace CodebridgeTestWebApi.DTOs
{
    public class DogDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("color")]
        public string Color { get; set; } = null!;

        [JsonPropertyName("tail_length")]
        public int TailLength { get; set; }

        [JsonPropertyName("weight")]
        public int Weight { get; set; }
    }

    public class CreateDogDto
    {
        [JsonPropertyName("name")]
        public string Name { get; set; } = null!;

        [JsonPropertyName("color")]
        public string Color { get; set; } = null!;

        [JsonPropertyName("tail_length")]
        public int? TailLength { get; set; }

        [JsonPropertyName("weight")]
        public int? Weight { get; set; }
    }
}
