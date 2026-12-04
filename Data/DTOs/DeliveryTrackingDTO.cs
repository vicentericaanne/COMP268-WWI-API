namespace DemoWebAPI.Data.DTOs
{
    public class DeliveryTrackingDTO
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateOnly OrderDate { get; set; }

        public DateOnly ExpectedDeliveryDate { get; set; }

        public DateTime? ConfirmedDeliveryTime { get; set; }

        public string CurrentStatus { get; set; } = string.Empty;

        public List<DeliveryEventDTO> DeliveryEvents { get; set; } = new();

        public bool HasDeliveryInformation { get; set; }

        public string DeliveryStatus { get; set; } = string.Empty;

        public string TrackingMessage { get; set; } = string.Empty;

        public string? TrackingReference { get; set; }

        public DateTime? LastEventTime { get; set; }

        public string? LastEvent { get; set; }

        public string? ConfirmedReceivedBy { get; set; }

        public List<DeliveryEventDTO> Events { get; set; } = new();
    }
}