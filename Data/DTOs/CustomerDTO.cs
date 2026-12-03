namespace DemoWebAPI.Data.DTOs
{
    public class CustomerDTO
    {
        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WebsiteUrl { get; set; } = null!;

        public string AddressLine1 { get; set; } = null!;

        public string? AddressLine2 { get; set; }

        public string? PrimaryContact { get; set; }
        public string? AlternateContact { get; set; }
        public string? DeliveryCity { get; set; }
        public string? DeliveryMethod { get; set; }

    }
}
