using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Contact.Requests
{
    public class ContactUsRequest
    {
        [JsonPropertyName("companyName")]
        public string companyName { set; get; } = string.Empty;
        [JsonPropertyName("userName")]
        public string userName { set; get; } = string.Empty;
        [JsonPropertyName("emailAddress")]
        public string emailAddress { set; get; } = string.Empty;
        [JsonPropertyName("phoneNumber")]
        public string phoneNumber { set; get; } = string.Empty;
        [JsonPropertyName("subject")]
        public string subject { set; get; } = string.Empty;
        [JsonPropertyName("message")]
        public string message { set; get; } = string.Empty;
    }
}
