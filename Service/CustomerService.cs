using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;

namespace DemoWebAPI.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CustomerDTO>> GetAllAsync()
        {
            var customers = await _repository.GetAllAsync();

            var customerDTOs = customers.Select(c => new CustomerDTO
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                PhoneNumber = c.PhoneNumber,
                DeliveryAddressLine1 = c.DeliveryAddressLine1,
                DeliveryAddressLine2 = c.DeliveryAddressLine2,
                WebsiteUrl = c.WebsiteUrl,
                PrimaryContact = c.PrimaryContactPerson?.FullName ?? string.Empty,
                AlternateContact = c.AlternateContactPerson?.FullName,
                DeliveryCity = c.DeliveryCity?.CityName ?? string.Empty,
                DeliveryMethod = c.DeliveryMethod?.DeliveryMethodName ?? string.Empty

            }).ToList();

            return customerDTOs;
        }

        public async Task<CustomerDTO?> GetByIdAsync(int id)
        {
            var customerEntity = await _repository.GetByIdAsync(id);

            if (customerEntity == null)
            {
                return null;
            }

            var customerDTO = new CustomerDTO
            {
                CustomerId = customerEntity.CustomerId,
                CustomerName = customerEntity.CustomerName,
                PhoneNumber = customerEntity.PhoneNumber,
                DeliveryAddressLine1 = customerEntity.DeliveryAddressLine1,
                DeliveryAddressLine2 = customerEntity.DeliveryAddressLine2,
                WebsiteUrl = customerEntity.WebsiteUrl,
                PrimaryContact = customerEntity.PrimaryContactPerson?.FullName ?? string.Empty,
                AlternateContact = customerEntity.AlternateContactPerson?.FullName,
                DeliveryCity = customerEntity.DeliveryCity?.CityName ?? string.Empty,
                DeliveryMethod = customerEntity.DeliveryMethod?.DeliveryMethodName ?? string.Empty
            };

            return customerDTO;
        }

        public async Task<CustomerDTO> AddAsync(CustomerDTO newCustomer)
        {
            var newCustomerEntity = new Customer
            {
                CustomerName = newCustomer.CustomerName,
                PhoneNumber = newCustomer.PhoneNumber,
                DeliveryAddressLine1 = newCustomer.DeliveryAddressLine1,
                DeliveryAddressLine2 = newCustomer.DeliveryAddressLine2,
                WebsiteUrl = newCustomer.WebsiteUrl,
                PostalCityId = 3,
                BillToCustomerId = 3,
                CustomerCategoryId = 1,
                PrimaryContactPersonId = 3,
                DeliveryMethodId = 8,
                DeliveryCityId = 3,
                CreditLimit = 20000m,
                AccountOpenedDate = DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-1)),
                StandardDiscountPercentage = 10m,
                IsStatementSent = true,
                IsOnCreditHold = false,
                PaymentDays = 60,
                FaxNumber = "306-775-7000",
                DeliveryRun = "C3",
                RunPosition = "03",
                DeliveryPostalCode = "S4P 3A3",
                PostalAddressLine1 = "PO Box 789",
                PostalAddressLine2 = "",
                PostalPostalCode = "S4P 3A3",
                LastEditedBy = 1
            };

            try
            {
                await _repository.AddAsync(newCustomerEntity);
                await _repository.SaveChangesAsync();
            }
            catch (Exception e)
            {
                throw new InvalidOperationException("Failed to add customer", e);
            }
            newCustomer.CustomerId = newCustomerEntity.CustomerId;

            return newCustomer;

        }


    }
}
