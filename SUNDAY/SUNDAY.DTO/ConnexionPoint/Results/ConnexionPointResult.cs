using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SalePoint.Results
{
    public class ConnexionPointResult
    {
        [JsonPropertyName("id")]
        public string? Id { get; set; }
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("address")]
        public string? Address { set; get; }

        [JsonPropertyName("place")]
        public string? Place { set; get; }

        [JsonPropertyName("city")]
        public string? City { set; get; }
    }
}
