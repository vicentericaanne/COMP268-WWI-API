using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Repositories;
using System.Text.Json;

namespace DemoWebAPI.Service
{
    public class DeliveryTrackingService : IDeliveryTrackingService
    {
        private readonly IOrdersRepository _ordersRepository;

        public DeliveryTrackingService(IOrdersRepository ordersRepository)
        {
            _ordersRepository = ordersRepository;
        }

        public async Task<DeliveryTrackingDTO?> GetTrackingByOrderIdAsync(int orderId)
        {
            // Find the order
            var order = await _ordersRepository.GetByIdAsync(orderId);

            if (order == null)
            {
                return null;
            }

            // Find the invoice associated with the order
            var invoice = await _ordersRepository.GetInvoiceByOrderIdAsync(orderId);

            // Store the delivery events here
            var deliveryEvents = new List<DeliveryEventDTO>();

            // Read the JSON delivery information, if available
            if (!string.IsNullOrWhiteSpace(invoice?.ReturnedDeliveryData))
            {
                try
                {
                    using JsonDocument document =
                        JsonDocument.Parse(invoice.ReturnedDeliveryData);

                    if (document.RootElement.TryGetProperty("Events", out var events)
                            && events.ValueKind == JsonValueKind.Array)
                    {
                        foreach (var item in events.EnumerateArray())
                        {
                            string eventName = string.Empty;
                            DateTime? eventTime = null;

                            if (item.TryGetProperty("Event", out var eventProperty))
                            {
                                eventName = eventProperty.GetString() ?? string.Empty;
                            }

                            if (item.TryGetProperty("EventTime", out var timeProperty))
                            {
                                if (DateTime.TryParse(
                                    timeProperty.GetString(),
                                    out var parsedTime))
                                {
                                    eventTime = parsedTime;
                                }
                            }

                            deliveryEvents.Add(new DeliveryEventDTO
                            {
                                Event = eventName,
                                EventTime = eventTime
                            });
                        }
                    }
                }
                catch (JsonException)
                {
                    // Keep the event list empty if the JSON data is invalid
                }
            }
            var latestEvent = deliveryEvents
    .OrderByDescending(e => e.EventTime)
    .FirstOrDefault();

            string currentStatus;

            if (invoice?.ConfirmedDeliveryTime != null)
            {
                currentStatus = "Delivered";
            }
            else if (latestEvent != null)
            {
                currentStatus = latestEvent.Event;
            }
            else
            {
                currentStatus = "Processing";
            }
            // Build and return the tracking information
            return new DeliveryTrackingDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer?.CustomerName ?? string.Empty,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                ConfirmedDeliveryTime = invoice?.ConfirmedDeliveryTime,
                CurrentStatus = currentStatus,
                DeliveryEvents = deliveryEvents,
                HasDeliveryInformation =
                    deliveryEvents.Count > 0 ||
                    invoice?.ConfirmedDeliveryTime != null
            };
        }
    }
}
