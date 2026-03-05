using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace SUNDAY.DTO.Solution.Results
{
    public class SolutionResult
    {
        [JsonPropertyName("name")]
        public string? Name { set; get; }
        [JsonPropertyName("price")]
        public int? Price { set; get; }
        [JsonPropertyName("description")]
        public string? Description { set; get; }
    }
}
