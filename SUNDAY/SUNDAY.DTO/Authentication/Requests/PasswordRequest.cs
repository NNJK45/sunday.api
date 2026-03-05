using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Authentication.Requests
{
    public class PasswordRequest
    {
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("password")]
        public string Password { get; set; } = string.Empty;

    }
}
