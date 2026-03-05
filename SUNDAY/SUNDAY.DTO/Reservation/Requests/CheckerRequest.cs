using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Reservation.Requests
{
    public class CheckerRequest
    {
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { set; get; } = string.Empty;
        [JsonPropertyName("code")]
        public string Code { set; get; } = string.Empty;
    }
}
