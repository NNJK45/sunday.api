using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Favorites.Results;

public class FavoriteResult
{
    [JsonPropertyName("id")]
    public string Id { set; get; } = string.Empty;
    [JsonPropertyName("thumbnail")]
    public string Thumbnail { set; get; } = string.Empty;
    [JsonPropertyName("title")]
    public string Title { set; get; } = string.Empty;
    [JsonPropertyName("location")]
    public string Location { set; get; } = string.Empty;
    [JsonPropertyName("eventDate")]
    public string EventDate { set; get; } = string.Empty;
}
