using Newtonsoft.Json;

namespace SUNDAY.DTO.Paiement.Results
{
    public class NoCashPaymentResult
    {
        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;

        [JsonProperty("data")]
        public Data Data { get; set; } = new();

        [JsonProperty("message")]
        public string Message { get; set; } = string.Empty;

        [JsonProperty("code")]
        public string? Code { get; set; } = null;

    }

    public class Data
    {
        [JsonProperty("amount")]
        public string Amount { get; set; } = string.Empty;

        [JsonProperty("initiatedAt")]
        public DateTimeOffset InitiatedAt { get; set; }

        [JsonProperty("orderId")]
        public string OrderId { get; set; } = string.Empty;

        [JsonProperty("phone")]
        public string Phone { get; set; } = string.Empty;

        [JsonProperty("id")]
        public string Id { get; set; } = string.Empty;

        [JsonProperty("status")]
        public string Status { get; set; } = string.Empty;
    }
}
