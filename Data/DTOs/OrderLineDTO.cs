namespace DemoWebAPI.Data.DTOs
{
    public class OrderLineDTO
    {

        public int OrderLineId { get; set; }
        public int OrderId { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public decimal? UnitPrice { get; set; }
        public OrderDTO? Order { get; set; }
    }
}



