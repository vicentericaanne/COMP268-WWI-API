using DemoWebAPI.Data.DTOs;

namespace DemoWebAPI.Service
{
    public interface IDeliveryTrackingService
    {
        Task<DeliveryTrackingDTO?> GetTrackingByOrderIdAsync(int orderId);
    }
}
