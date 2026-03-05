using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Contact.Requests
{
    public class ContactRequest
    {
        [JsonPropertyName("id")]
        public string Id { set; get; } = string.Empty;
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("emailAddress")]
        public string EmailAddress { set; get; } = string.Empty;
        [JsonPropertyName("whatsAppPhoneNumber")]
        public string WhatsAppPhoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("useToContactMe")]
        public bool UseToContactMe { set; get; } = false;
    }
}
