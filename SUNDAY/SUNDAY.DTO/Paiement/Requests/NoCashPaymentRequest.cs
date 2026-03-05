using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Paiement.Requests
{
    public class NoCashPaymentRequest
    {
        [JsonPropertyName("i_space_key")]
        public string i_space_key { get; set; } = string.Empty;

        [JsonPropertyName("app_space_key")]
        public string app_space_key { get; set; } = string.Empty;

        [JsonPropertyName("order_id")]
        public string order_id { get; set; } = string.Empty;

        [JsonPropertyName("amount")]
        public string amount { get; set; } = string.Empty;

        [JsonPropertyName("country")]
        public string country { get; set; } = string.Empty;

        [JsonPropertyName("payment_method")]
        public string payment_method { get; set; } = string.Empty;

        [JsonPropertyName("payment_type")]
        public string payment_type { get; set; } = string.Empty;

        [JsonPropertyName("callback_url")]
        public string callback_url { get; set; } = string.Empty;

        [JsonPropertyName("user_data")]
        public UserData user_data { get; set; } = new();
    }

    public class UserData
    {
        [JsonProperty("user_phone")]
        public string user_phone { get; set; } = string.Empty;
    }

}
