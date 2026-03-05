using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Participant.Results;

public class ParticipantCountResult
{
    [JsonPropertyName("present")]
    public int Present { set; get; }
    [JsonPropertyName("abscent")]
    public int Abscent { set; get; }
    [JsonPropertyName("reserved")]
    public int Reserved { set; get; }
}
