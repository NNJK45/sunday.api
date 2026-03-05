using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Manager.Requests
{
    public class ThumbnailRequest
    {
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("thumbnail")]
        public string Thumbnail { set; get; } = string.Empty;
    }
}
