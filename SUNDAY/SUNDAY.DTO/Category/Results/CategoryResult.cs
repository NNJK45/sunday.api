using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Category.Results
{
    public class CategoryResult
    {
        [JsonPropertyName("name")]
        public string Name { set; get; } = string.Empty;
        [JsonPropertyName("thumbnail")]
        public string Thumbnail { set; get; } = string.Empty;
    }
}
