using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SubAccount.Results
{
    public class EditSubAccountResult
    {
        [JsonPropertyName("emailAddress")]
        public string EmailAddress { set; get; } = string.Empty;
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("password")]
        public string Password { set; get; } = string.Empty;
    }
}
