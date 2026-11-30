using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        //        private static readonly List<Order> Orders = new()

        //{
        //    new Order { Id = 101, OrderDate = DateTime.Parse("2025-09-01"), Name = "Wide World Importers", TotalAmount = 1240.50m },
        //    new Order { Id = 102, OrderDate = DateTime.Parse("2025-09-02"), Name = "Tailspin Toys Wholesale", TotalAmount = 880.75m },
        //    new Order { Id = 103, OrderDate = DateTime.Parse("2025-09-03"), Name = "Northwind Traders", TotalAmount = 1512.00m },
        //    new Order { Id = 104, OrderDate = DateTime.Parse("2025-09-03"), Name = "Coho Winery", TotalAmount = 675.30m },
        //    new Order { Id = 105, OrderDate = DateTime.Parse("2025-09-04"), Name = "Adventure Works Retail", TotalAmount = 2450.00m },
        //    new Order { Id = 106, OrderDate = DateTime.Parse("2025-09-05"), Name = "Lucerne Publishing", TotalAmount = 1395.90m },
        //    new Order { Id = 107, OrderDate = DateTime.Parse("2025-09-05"), Name = "Contoso Traders LLC", TotalAmount = 324.00m },
        //    new Order { Id = 108, OrderDate = DateTime.Parse("2025-09-06"), Name = "Sal’s Auto Parts", TotalAmount = 798.25m },
        //    new Order { Id = 109, OrderDate = DateTime.Parse("2025-09-07"), Name = "Woodgrove Bank", TotalAmount = 1920.60m },
        //    new Order { Id = 110, OrderDate = DateTime.Parse("2025-09-07"), Name = "Blue Yonder Logistics", TotalAmount = 1102.40m },
        //    new Order { Id = 111, OrderDate = DateTime.Parse("2025-09-08"), Name = "Margie's Travel", TotalAmount = 315.00m },
        //    new Order { Id = 112, OrderDate = DateTime.Parse("2025-09-09"), Name = "Graphic Design Extraordinaire", TotalAmount = 143.75m },
        //    new Order { Id = 113, OrderDate = DateTime.Parse("2025-09-09"), Name = "Fabrikam, Inc.", TotalAmount = 2289.00m },
        //    new Order { Id = 114, OrderDate = DateTime.Parse("2025-09-10"), Name = "Northrop Grumman Solutions", TotalAmount = 1645.20m },
        //    new Order { Id = 115, OrderDate = DateTime.Parse("2025-09-11"), Name = "Lucia’s Boutique", TotalAmount = 945.00m },
        //    new Order { Id = 116, OrderDate = DateTime.Parse("2025-09-11"), Name = "Wingtip Toys", TotalAmount = 1380.00m },
        //    new Order { Id = 117, OrderDate = DateTime.Parse("2025-09-12"), Name = "Trey Research Inc.", TotalAmount = 1267.80m },
        //    new Order { Id = 118, OrderDate = DateTime.Parse("2025-09-13"), Name = "Proseware Supplies", TotalAmount = 799.90m },
        //    new Order { Id = 119, OrderDate = DateTime.Parse("2025-09-13"), Name = "Humongous Insurance Co.", TotalAmount = 1580.45m },
        //    new Order { Id = 120, OrderDate = DateTime.Parse("2025-09-14"), Name = "Bedecs Anna", TotalAmount = 234.60m }
        //};
        //[HttpGet]
        //public ActionResult<IEnumerable<Order>> GetAll()
        //{
        //    //Ok produces a status 200 HTTP code
        //    //JSON data is returned
        //    return Ok(Orders);
        //}
        //[HttpGet("{id}")]
        //public ActionResult<Order> GetById(int id)

        //{
        //    //search the orders list for the Id who matches the passed in id
        //    Order order = Orders.FirstOrDefault(o => o.Id == id);

        //    if (order == null)
        //    {
        //        //return 404 error
        //        return NotFound(); //404

        //    }
        //    //k returns 200 + JSON
        //    return Ok(order); //200
        //}

        //private readonly IOrdersRepository _orderRepository;

        //public OrdersController(IOrdersRepository repository)
        //{
        //    _orderRepository = repository;
        //}

        //// GET /api/Orders
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Order>>> GetAll()
        //{
        //    var orders = await _orderRepository.GetAllAsync();
        //    return Ok(orders);
        //}

        //// GET /api/Orders/{id}
        //[HttpGet("{id}")]
        //public async Task<ActionResult<Order>> GetById(int id)
        //{
        //    var order = await _orderRepository.GetByIdAsync(id);

        //    if (order == null)
        //    {
        //        return NotFound();
        //    }

        //    return Ok(order);
        //}
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        // GET /api/Orders
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAll(
            [FromQuery] int? customerId)
        {
            if (customerId.HasValue)
            {
                var orders = await _orderService.GetByCustomerAsync(customerId);
                return Ok(orders);
            }
            else
            {
                var orders = await _orderService.GetAllAsync();
                return Ok(orders);
            }
        }

        // GET /api/Orders/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<OrderDTO>> GetById(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound();
            }

            return Ok(order);
        }
    }
}