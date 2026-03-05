using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Authentication.Results
{
    public class AuthResult
    {
        [JsonPropertyName("id")]
        public string? Id { set; get; }
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("emailAddress")]
        public string? EmailAddress { set; get; }
        [JsonPropertyName("thumbnail")]
        public string? Thumbnail { set; get; }
        [JsonPropertyName("role")]
        public string? Role { set; get; }
    }
}
