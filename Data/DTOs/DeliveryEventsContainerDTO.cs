using System.Text.Json.Serialization;

namespace DemoWebAPI.Data.DTOs
{
    public class DeliveryEventsContainerDTO
    {
        [JsonPropertyName("Events")]
        public List<DeliveryEventDTO> Events { get; set; } = new();
    }
}
