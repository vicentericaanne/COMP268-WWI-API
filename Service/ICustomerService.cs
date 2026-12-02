using DemoAPI.Data.DTOs;

namespace DemoAPI.Service
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerDTO>> GetAllAsync();

        Task<CustomerDTO?> GetByIdAsync(int id);

        Task<CustomerDTO> AddAsync(CustomerDTO newCustomer);

    }
}
