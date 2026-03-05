using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Manager.Results
{
    public class ManagerResult
    {
        [JsonPropertyName("isCompany")]
        public bool IsCompany { get; set; } = false;
        [JsonPropertyName("CompagnyName")]
        public string CompagnyName { set; get; } = string.Empty;
        [JsonPropertyName("compagnyType")]
        public string CompagnyType { set; get; } = string.Empty;
        [JsonPropertyName("totalsEvents")]
        public double TotalsEvents { set; get; } = 0;
        [JsonPropertyName("createdDate")]
        public DateTime CreatedDate { set; get; }
    }
}
