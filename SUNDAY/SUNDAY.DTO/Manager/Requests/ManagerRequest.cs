using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Manager.Requests
{
    public class ManagerRequest
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("fullName")]
        public string FullName { set; get; } = string.Empty;
        [JsonPropertyName("accountType")]
        public string AccountType { get; set; } = string.Empty;
        [JsonPropertyName("CompagnyName")]
        public string CompagnyName { set; get; } = string.Empty;
        [JsonPropertyName("compagnyType")]
        public string CompagnyType { set; get; } = string.Empty;
    }
}
