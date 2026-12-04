using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Repositories;
using System.Text.Json;

namespace DemoWebAPI.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrdersRepository _orderRepository;

        public OrderService(IOrdersRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _orderRepository.GetAllAsync();

            return orders.Select(MapOrder).ToList();
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _orderRepository.GetByIdAsync(id);

            if (order == null)
            {
                return null;
            }

            return MapOrder(order);
        }

        public async Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId)
        {
            var orders =
                await _orderRepository.GetByCustomerAsync(customerId);

            return orders.Select(MapOrder).ToList();
        }

        private static OrderDTO MapOrder(Models.Order order)
        {
            return new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                SalespersonId = order.SalespersonPersonId,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber =
                    order.CustomerPurchaseOrderNumber,

                OrderLines = order.OrderLines.Select(line =>
                    new OrderLineDTO
                    {
                        OrderLineId = line.OrderLineId,
                        OrderId = line.OrderId,
                        Description = line.Description,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    }).ToList()
            };
        }

        public async Task<DeliveryTrackingDTO?> GetTrackingByOrderIdAsync(
            int orderId)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
            {
                return null;
            }

            var invoice =
                await _orderRepository.GetLatestInvoiceByOrderIdAsync(orderId);

            var result = new DeliveryTrackingDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                DeliveryStatus = "Tracking information unavailable",
                TrackingMessage =
                    "No delivery tracking events are currently available."
            };

            if (invoice == null)
            {
                if (order.PickingCompletedWhen == null)
                {
                    result.DeliveryStatus = "Processing";
                    result.TrackingMessage =
                        "The order has not yet recorded completion of picking.";
                }

                return result;
            }

            result.ConfirmedDeliveryTime = invoice.ConfirmedDeliveryTime;
            result.ConfirmedReceivedBy = invoice.ConfirmedReceivedBy;

            if (string.IsNullOrWhiteSpace(invoice.ReturnedDeliveryData))
            {
                return result;
            }

            try
            {
                var container =
                    JsonSerializer.Deserialize<DeliveryEventsContainerDTO>(
                        invoice.ReturnedDeliveryData,
                        new JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });

                if (container == null || container.Events.Count == 0)
                {
                    return result;
                }

                result.Events = container.Events
                    .OrderBy(e => e.EventTime)
                    .ToList();

                var latestEvent = result.Events
                    .OrderByDescending(e => e.EventTime)
                    .First();

                result.LastEvent = latestEvent.Event;
                result.LastEventTime = latestEvent.EventTime;
                result.TrackingReference = latestEvent.ConNote;

                if (string.Equals(
                    latestEvent.Status,
                    "Delivered",
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.DeliveryStatus = "Delivered";
                    result.TrackingMessage =
                        "The delivery record confirms that the order was delivered.";
                }
                else if (string.Equals(
                    latestEvent.Event,
                    "DeliveryAttempt",
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.DeliveryStatus = "Delivery attempted";
                    result.TrackingMessage =
                        latestEvent.Comment ??
                        "A delivery attempt was recorded, but delivery was not confirmed.";
                }
                else if (string.Equals(
                    latestEvent.Event,
                    "Ready for collection",
                    StringComparison.OrdinalIgnoreCase))
                {
                    result.DeliveryStatus = "Ready for collection";
                    result.TrackingMessage =
                        "The delivery record indicates that the order is ready for collection.";
                }
                else
                {
                    result.DeliveryStatus = "Tracking update available";
                    result.TrackingMessage =
                        "A delivery event is available. Check the event history for details.";
                }
            }
            catch (JsonException)
            {
                result.DeliveryStatus = "Tracking information unavailable";
                result.TrackingMessage =
                    "The delivery information could not be read.";
            }

            return result;
        }
    }
}