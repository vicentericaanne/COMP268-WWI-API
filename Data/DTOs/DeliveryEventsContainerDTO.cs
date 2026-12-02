using System.Text.Json.Serialization;

namespace DemoAPI.Data.DTOs
{
    public class DeliveryEventsContainerDTO
    {
        [JsonPropertyName("Events")]
        public List<DeliveryEventDTO> Events { get; set; } = new();
    }
}
