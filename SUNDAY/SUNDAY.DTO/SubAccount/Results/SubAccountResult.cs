using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SubAccount.Results
{
    public class SubAccountResult
    {
        [JsonPropertyName("id")]
        public string Id { set; get; } = string.Empty;
        [JsonPropertyName("accountId")]
        public string AccountId { set; get; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { set; get; } = string.Empty;
        [JsonPropertyName("thumbnail")]
        public string Thumbnail { set; get; } = string.Empty;
        [JsonPropertyName("emailAddress")]
        public string EmailAddress { set; get; } = string.Empty;
        [JsonPropertyName("role")]
        public string Role { set; get; } = string.Empty;
    }
}
