using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace DemoWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrdersController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrderDTO>>> GetAllAsync()
        {
            var orders = await _orderService.GetAllAsync();

            return Ok(orders);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrderDTO>> GetByIdAsync(int id)
        {
            var order = await _orderService.GetByIdAsync(id);

            if (order == null)
            {
                return NotFound(new
                {
                    message = "No matching order was found."
                });
            }

            return Ok(order);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync(
            [FromQuery] int? customerId,
            [FromQuery] int? orderId)
        {
            if (orderId.HasValue)
            {
                var order = await _orderService.GetByIdAsync(orderId.Value);

                if (order == null)
                {
                    return NotFound(new
                    {
                        message = "No matching order was found."
                    });
                }

                return Ok(new List<OrderDTO> { order });
            }

            if (customerId.HasValue)
            {
                var orders =
                    await _orderService.GetByCustomerAsync(customerId);

                if (!orders.Any())
                {
                    return NotFound(new
                    {
                        message = "No matching orders were found."
                    });
                }

                return Ok(orders);
            }

            return BadRequest(new
            {
                message = "Enter a Customer ID or Order Number."
            });
        }

        [HttpGet("{id:int}/tracking")]
        public async Task<IActionResult> GetTrackingAsync(int id)
        {
            var tracking =
                await _orderService.GetTrackingByOrderIdAsync(id);

            if (tracking == null)
            {
                return NotFound(new
                {
                    message = "No matching order was found."
                });
            }

            return Ok(tracking);
        }
    }
}









//{
//    [ApiController]
//    [Route("api/[controller]")]
//    public class OrdersController : ControllerBase
//    {
//        private readonly IOrdersRepository _ordersRepository;

//        public OrdersController(IOrdersRepository repository)
//        {
//            _ordersRepository = repository;
//        }

//        // GET: api/orders
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Order>>> GetAll()
//        {
//            var orders = await _ordersRepository.GetAllAsync();

//            //Ok produces a status 200 HTTP coode
//            //JSON data is returned
//            return Ok(orders);
//        }
//        // GET: api/orders/101
//        [HttpGet("{id}")]
//        public async Task<ActionResult<Order>> GetById(int id)
//        {
//            var order = await _ordersRepository.GetByIdAsync(id);

//            if (order == null)
//            {
//                //return 404 error
//                return NotFound(); //404
//            }
//            //ok returns 200 + JSON
//            return Ok(order); //200
//        }
//    }
//    }

