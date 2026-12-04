using DemoWebAPI.Models;

namespace DemoWebAPI.Repositories
{
    public interface IOrdersRepository
    {
        Task<IEnumerable<Order>> GetAllAsync();

        Task<Order?> GetByIdAsync(int id);

        Task<IEnumerable<Order>> GetByCustomerAsync(int? customerId);

        Task<Invoice?> GetLatestInvoiceByOrderIdAsync(int orderId);

        Task<Invoice?> GetInvoiceByOrderIdAsync(int orderId);
    }
}