using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Paiement.Requests
{
    public class PaieRequest
    {
        [JsonPropertyName("transaction_amount")]
        public string transaction_amount { get; set; } = string.Empty;
        [JsonPropertyName("transaction_currency")]
        public string transaction_currency { get; set; } = string.Empty;
        [JsonPropertyName("transaction_reason")]
        public string transaction_reason { get; set; } = string.Empty;
        [JsonPropertyName("app_transaction_ref")]
        public string app_transaction_ref { get; set; } = string.Empty;
        [JsonPropertyName("customer_phone_number")]
        public string customer_phone_number { get; set; } = string.Empty;
        [JsonPropertyName("customer_name")]
        public string customer_name { get; set; } = string.Empty;
        [JsonPropertyName("customer_email")]
        public string customer_email { get; set; } = string.Empty;
        [JsonPropertyName("customer_lang")]
        public string customer_lang { get; set; } = string.Empty;
    }
}
