using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SubAccount.Results
{
    public class SubAccountRoleResult
    {
        [JsonPropertyName("role")]
        public string Role { set; get; } = string.Empty;
        [JsonPropertyName("total")]
        public int Total { set; get; }
        [JsonPropertyName("accounts")]
        public List<SubAccountResult>? Accounts { set; get; }
    }
}
