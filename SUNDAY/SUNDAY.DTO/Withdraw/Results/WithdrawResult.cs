using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Withdraw.Results
{
    public class WithdrawResult
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
        [JsonPropertyName("message")]
        public string Message { get; set; } = string.Empty;
        [JsonPropertyName("transaction_ref")]
        public string Transaction_ref { get; set; } = string.Empty;
    }
}
