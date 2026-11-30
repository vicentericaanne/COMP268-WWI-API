using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Repositories;

namespace DemoWebAPI.Service
{
    public class OrderService : IOrderService
    {
        private readonly IOrdersRepository _repository;

        public OrderService(IOrdersRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<OrderDTO>> GetAllAsync()
        {
            var orders = await _repository.GetAllAsync();

            var orderDTOs = orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                SalespersonPersonId = o.SalespersonPersonId,
                OrderDate = o.OrderDate,
                ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(line => new OrderLineDTO
                {
                    OrderLineId = line.OrderLineId,
                    OrderId = line.OrderId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice
                }).ToList()
            }).ToList();

            return orderDTOs;
        }

        public async Task<OrderDTO?> GetByIdAsync(int id)
        {
            var order = await _repository.GetByIdAsync(id);

            if (order == null)
            {
                return null;
            }

            var orderDTO = new OrderDTO
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                SalespersonPersonId = order.SalespersonPersonId,
                OrderDate = order.OrderDate,
                ExpectedDeliveryDate = order.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = order.CustomerPurchaseOrderNumber,
                OrderLines = order.OrderLines.Select(line => new OrderLineDTO
                {
                    OrderLineId = line.OrderLineId,
                    OrderId = line.OrderId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice
                }).ToList()
            };

            return orderDTO;
        }

        public async Task<IEnumerable<OrderDTO>> GetByCustomerAsync(int? customerId)
        {
            var orders = await _repository.GetByCustomerAsync(customerId);

            var orderDTOs = orders.Select(o => new OrderDTO
            {
                OrderId = o.OrderId,
                CustomerId = o.CustomerId,
                SalespersonPersonId = o.SalespersonPersonId,
                OrderDate = o.OrderDate,
                ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,
                OrderLines = o.OrderLines.Select(line => new OrderLineDTO
                {
                    OrderLineId = line.OrderLineId,
                    OrderId = line.OrderId,
                    Description = line.Description,
                    Quantity = line.Quantity,
                    UnitPrice = line.UnitPrice
                }).ToList()
            }).ToList();
            return orderDTOs;
        }
    }
}