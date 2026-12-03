namespace DemoWebAPI.Models
{
    public class Invoice
    {
        public int InvoiceId { get; set; }

        public int? OrderId { get; set; }

        public DateOnly InvoiceDate { get; set; }

        public string? ReturnedDeliveryData { get; set; }

        public DateTime? ConfirmedDeliveryTime { get; set; }

        public string? ConfirmedReceivedBy { get; set; }
    }
}
