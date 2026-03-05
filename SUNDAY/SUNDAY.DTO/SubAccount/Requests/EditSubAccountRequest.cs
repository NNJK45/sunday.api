using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace SUNDAY.DTO.SubAccount.Requests
{
    public class EditSubAccountRequest
    {
        [JsonPropertyName("id")]
        [Required]
        public required string Id { set; get; }
        [JsonPropertyName("fullName")]
        [Required]
        public required string FullName { set; get; }
        [JsonPropertyName("email")]

        public string Email { get; set; } = string.Empty;
        [JsonPropertyName("phoneNumber")]

        public string PhoneNumber { get; set; } = string.Empty;
        [JsonPropertyName("role")]
        public required string Role { set; get; }
    }
}
