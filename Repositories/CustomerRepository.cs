using DemoWebAPI.Data;
using DemoWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoWebAPI.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        //private readonly AppDbContext _context;

        //public CustomerRepository(AppDbContext context)
        //{
        //    _context = context;
        //}

        private readonly WideWorldContext _context;

        public CustomerRepository(WideWorldContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .OrderBy(c => c.CustomerId)
                .Select(c => new Customer
                {
                    CustomerId = c.CustomerId,
                    CustomerName = c.CustomerName,
                    PhoneNumber = c.PhoneNumber,
                    WebsiteUrl = c.WebsiteUrl,
                    DeliveryAddressLine1 = c.DeliveryAddressLine1,
                    DeliveryAddressLine2 = c.DeliveryAddressLine2,

                    PrimaryContactPerson = new Person
                    {
                        PersonId = c.PrimaryContactPerson.PersonId,
                        FullName = c.PrimaryContactPerson.FullName
                    },

                    AlternateContactPerson =
                        c.AlternateContactPerson == null
                            ? null
                            : new Person
                            {
                                PersonId = c.AlternateContactPerson.PersonId,
                                FullName = c.AlternateContactPerson.FullName
                            },

                    DeliveryCity = new City
                    {
                        CityId = c.DeliveryCity.CityId,
                        CityName = c.DeliveryCity.CityName
                    },

                    DeliveryMethod = new DeliveryMethod
                    {
                        DeliveryMethodId = c.DeliveryMethod.DeliveryMethodId,
                        DeliveryMethodName = c.DeliveryMethod.DeliveryMethodName
                    }
                })
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id)
        {
            //return await _context.Customers.FindAsync(id);
            return await _context.Customers
                .Include(c => c.PrimaryContactPerson)
                .Include(c => c.AlternateContactPerson)
                .Include(c => c.DeliveryCity)
                .Include(c => c.DeliveryMethod)
                .FirstOrDefaultAsync(c => c.CustomerId == id);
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
