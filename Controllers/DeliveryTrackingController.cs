using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DeliveryTrackingController : ControllerBase
    {
        private readonly IDeliveryTrackingService _deliveryTrackingService;

        public DeliveryTrackingController(
            IDeliveryTrackingService deliveryTrackingService)
        {
            _deliveryTrackingService = deliveryTrackingService;
        }

        [HttpGet("{orderId:int}")]
        public async Task<IActionResult> GetTracking(int orderId)
        {
            var tracking = await _deliveryTrackingService
                .GetTrackingByOrderIdAsync(orderId);

            if (tracking == null)
            {
                return NotFound(new
                {
                    message = $"Order {orderId} was not found."
                });
            }

            if (!tracking.HasDeliveryInformation)
            {
                return Ok(new
                {
                    tracking.OrderId,
                    tracking.CustomerId,
                    tracking.OrderDate,
                    tracking.ExpectedDeliveryDate,
                    tracking.CurrentStatus,
                    message = "Delivery information is currently unavailable. Check back later for updates."
                });
            }

            return Ok(tracking);
        }
    }
}
