
using DemoWebAPI.Data;
using DemoWebAPI.Models;
using WorldWideApi.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    public class OrderRepository : IOrdersRepository
    {
        private readonly WideWorldContext _context;

        public OrderRepository(WideWorldContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            return await _context.Orders
                .Include(o => o.OrderLines)
                .ToListAsync();
        }

        public async Task<Order?> GetByIdAsync(int id)
        {
            return await _context.Orders
                .Include(o => o.OrderLines)
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(o => o.OrderId == id);
        }

        // Retrieve invoice and delivery information using Order ID
        public async Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId)
        {
            return await _context.Invoices
                .AsNoTracking()
                .FirstOrDefaultAsync(i => i.OrderId == orderId);
        }

        public async Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId)
        {
            return await _context.Orders
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.OrderId)
                .Take(5)
                .Select(o => new Order
                {
                    OrderId = o.OrderId,
                    CustomerId = o.CustomerId,
                    SalespersonPersonId = o.SalespersonPersonId,
                    OrderDate = o.OrderDate,
                    ExpectedDeliveryDate = o.ExpectedDeliveryDate,
                    CustomerPurchaseOrderNumber = o.CustomerPurchaseOrderNumber,

                    OrderLines = o.OrderLines.Select(line => new OrderLine
                    {
                        OrderLineId = line.OrderLineId,
                        OrderId = line.OrderId,
                        Description = line.Description,
                        Quantity = line.Quantity,
                        UnitPrice = line.UnitPrice
                    }).ToList()
                })
                .ToListAsync();
        }
    }
}
