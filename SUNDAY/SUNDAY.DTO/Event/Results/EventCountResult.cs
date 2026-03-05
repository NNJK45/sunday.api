using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Event.Results;

public class EventCountResult
{
    [JsonPropertyName("availlablePlace")]
    public int AvaillablePlace { set; get; }
    [JsonPropertyName("participantCount")]
    public int ParticipantCount { set; get; }
    [JsonPropertyName("totalParticipants")]
    public int TotalParticipants { set; get; }
}
