using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Authentication.Requests
{
    public class RegisterDTO
    {
        [JsonPropertyName("fullName")]
        [Required]
        public required string FullName { set; get; }
        [JsonPropertyName("email")]
        [Required, EmailAddress]
        public required string Email { get; set; }
        [JsonPropertyName("phoneNumber")]
        [Required, Phone]
        public required string PhoneNumber { get; set; }
        [JsonPropertyName("password")]
        [Required]
        public required string Password { get; set; }
    }
}
