using System.Text.Json.Serialization;

namespace DemoWebAPI.Data.DTOs
{
    public class DeliveryEventDTO
    {
        public string Event { get; set; } = string.Empty;

        public DateTime? EventTime { get; set; }

        public string? ConNote { get; set; }

        [JsonPropertyName("DriverID")]
        public int? DriverId { get; set; }

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        public string? Status { get; set; }

        public string? Comment { get; set; }
    }
}