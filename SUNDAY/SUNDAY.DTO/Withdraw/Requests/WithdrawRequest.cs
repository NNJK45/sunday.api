using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Withdraw.Requests
{
    public class WithdrawRequest
    {

        [JsonPropertyName("userName")]
        public string UserName { set; get; } = string.Empty;
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("amountToWithdraw")]
        public double AmountToWithdraw { set; get; }
        [JsonPropertyName("email")]
        public string Email { set; get; } = string.Empty;
        [JsonPropertyName("orderId")]
        public string OrderId { get; set; } = string.Empty;
        [JsonPropertyName("withdrawMethod")]
        public string WithdrawMethod { set; get; } = string.Empty;
        [JsonPropertyName("withdrawPhoneNumber")]
        public string WithdrawPhoneNumber { set; get; } = string.Empty;
    }
}
