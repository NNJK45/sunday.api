using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DAL.Models.Transaction
{
  
    public class TransactionResult
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;
        [JsonPropertyName("userId")]
        public string UserId { set; get; } = string.Empty;
        [JsonPropertyName("name")]
        public string Name { set; get; } = string.Empty;
        [JsonPropertyName("action")]
        public string Action { set; get; } = string.Empty;
        [JsonPropertyName("amount")]
        public double Amount { set; get; } = 0;
        [JsonPropertyName("description")]
        public string Description { set;get; } = string.Empty;
        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { set; get; }

    }
}
