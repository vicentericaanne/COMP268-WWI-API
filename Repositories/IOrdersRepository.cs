using DemoWebAPI.Models;
using WorldWideApi.Models;

namespace DemoWebAPI.Repositories
{
    public interface IOrdersRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId);
        Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId);
    }
}