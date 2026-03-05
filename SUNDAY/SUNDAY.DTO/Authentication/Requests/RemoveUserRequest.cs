using System.Text.Json.Serialization;

namespace SUNDAY.DTO.Authentication.Requests;

public class RemoveUserRequest
{
    [JsonPropertyName("userId")]
    public string UserId { set; get; } = string.Empty;
}
