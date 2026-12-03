namespace DemoWebAPI.Data.DTOs
{
    public class DeliveryTrackingDTO
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public DateOnly ExpectedDeliveryDate { get; set; }

        public string DeliveryStatus { get; set; } = "";

        public string TrackingMessage { get; set; } = "";

        public string? TrackingReference { get; set; }

        public DateTime? LastEventTime { get; set; }

        public string? LastEvent { get; set; }

        public string? ConfirmedReceivedBy { get; set; }

        public DateTime? ConfirmedDeliveryTime { get; set; }

        public List<DeliveryEventDTO> Events { get; set; } = new();
    }
}
