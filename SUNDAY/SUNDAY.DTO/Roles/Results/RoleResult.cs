using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Roles.Results
{
    public class RoleResult
    {
        [JsonPropertyName("userId")]
        public string? UserId { get; set; }

        [JsonPropertyName("role")]
        public string? Role { get; set; }
        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { set; get; }

        [JsonPropertyName("modifiedDate")]
        public DateTime ModifiedDate { set; get; }

        [JsonPropertyName("deleted")]
        public bool Deleted { set; get; }
    }
}
