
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
                .Take(10)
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
                .Include(o => o.OrderLines)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        public async Task<Invoice?> GetLatestInvoiceByOrderIdAsync(int orderId)
        {
            return await _context.Invoices
                .Where(i => i.OrderId == orderId)
                .OrderByDescending(i => i.InvoiceDate)
                .ThenByDescending(i => i.InvoiceId)
                .FirstOrDefaultAsync();
        }

    }
}
