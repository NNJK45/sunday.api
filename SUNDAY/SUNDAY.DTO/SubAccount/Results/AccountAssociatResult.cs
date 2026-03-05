using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SubAccount.Results
{
    public class AccountAssociatResult
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("thumbnail")]
        public string Thumbnail { get; set; } = string.Empty;
        [JsonPropertyName("emailAddress")]
        public string EmailAddress { set; get; } = string.Empty;
        [JsonPropertyName("role")]
        public string Role { set; get; } = string.Empty;
    }
}
