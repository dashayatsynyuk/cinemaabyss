using System.Text.Json.Serialization;

namespace EventsService.Models
{
    public class UserEvent
    {

        [JsonPropertyName("user_id")]
        public int UserId { get; set; }

        [JsonPropertyName("username")]
        public string? Username { get; set; }

        [JsonPropertyName("email")]
        public string? Email { get; set; }

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; }

        [JsonPropertyName("action")]
        public string? Action { get; set; }
    }
}
