namespace DemoWebAPI.Data.DTOs
{
    public class CustomerDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string WebsiteUrl { get; set; } = null!;
        public string DeliveryAddressLine1 { get; set; } = null!;
        public string? DeliveryAddressLine2 { get; set; }
        public string PrimaryContact { get; set; } = string.Empty;
        public string? AlternateContact {  get; set; }
        public string DeliveryCity { get; set; } = string.Empty;
        public string DeliveryMethod { get; set; } = string.Empty;

        public ICollection<OrderDTO> Orders { get; set; } = new List<OrderDTO>();
    }
}