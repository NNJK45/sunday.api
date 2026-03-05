using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Account.Results
{
    public class AccountResult
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("amount")]
        public double Amount { set; get; } = 0;
        [JsonPropertyName("cashAmount")]
        public double CashAmount { set; get; } = 0;
        [JsonPropertyName("sundayDebtAmount")]
        public double SundayDebtAmount { set; get; } = 0;
        [JsonPropertyName("totalEvents")]
        public double TotalEvents { set; get; } = 0;
        [JsonPropertyName("isCompany")]
        public bool IsCompany { get; set; } = false;
    }
}
