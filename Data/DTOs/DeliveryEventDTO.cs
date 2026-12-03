using System.Text.Json.Serialization;

namespace DemoWebAPI.Data.DTOs
{
    public class DeliveryEventDTO
    {
        [JsonPropertyName("Event")]
        public string? Event { get; set; }

        [JsonPropertyName("EventTime")]
        public DateTime? EventTime { get; set; }

        [JsonPropertyName("ConNote")]
        public string? ConNote { get; set; }

        [JsonPropertyName("DriverID")]
        public int? DriverId { get; set; }

        [JsonPropertyName("Latitude")]
        public double? Latitude { get; set; }

        [JsonPropertyName("Longitude")]
        public double? Longitude { get; set; }

        [JsonPropertyName("Status")]
        public string? Status { get; set; }

        [JsonPropertyName("Comment")]
        public string? Comment { get; set; }
    }
}
