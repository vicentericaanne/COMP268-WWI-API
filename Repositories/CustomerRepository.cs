using DemoWebAPI.Models;
using DemoWebAPI.Data;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly WideWorldContext _context;

        public CustomerRepository(WideWorldContext context)
        {
            _context = context;
        }


        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
            .Include(c => c.PrimaryContactPerson)
            .Include(c => c.AlternateContactPerson)
            .Include(c => c.DeliveryCity)
            .Include(c => c.DeliveryMethod)
            .OrderBy(c => c.CustomerId)
            .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            return await _context.Customers.FindAsync(id);
        }

        public async Task AddAsync(Customer customer)
        {
            await _context.Customers.AddAsync(customer);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

    }
}
