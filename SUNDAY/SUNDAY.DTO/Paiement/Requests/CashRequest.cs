using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Paiement.Requests
{
    public class CashRequest
    {
        [JsonPropertyName("name")]
        public string Name { set; get; } = string.Empty;
        [JsonPropertyName("code")]
        public string Code { set; get; } = string.Empty;
    }
}
