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
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }


        //GET /Customers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CustomerDTO>>> GetAll()
        {
            var customers = await _service.GetAllAsync();
            //Ok produces a status 200 HTTP code
            //provide the full list of customers. 
            return Ok(customers);
        }


        //GET /Customers/id
        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerDTO>> GetById(int id)
        {
            //search the customers list for the customer who matches the passed in ID. 
            var customer = await _service.GetByIdAsync(id);
            //if no customer was found
            if (customer == null)
            {
                return NotFound(); //returns 404
            }
            //if not a 404, then it is found
            //send OK (200) + customer as JSON representation
            return Ok(customer);
        }


        [HttpPost]
        public async Task<ActionResult<CustomerDTO>> Create([FromBody] CustomerDTO newCustomer)
        {
            //Call the repository to add the new customer, nothing is returned as a result
            await _service.AddAsync(newCustomer);

            //returns a 201 with the new customer retrieved using GetById
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

    }
}






//    {
//        private readonly ICustomerRepository _customerRepository;

//        public CustomersController(ICustomerRepository repository)
//        {
//            _customerRepository = repository;
//        }


//        //GET /Customers
//        [HttpGet]
//        public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
//        {
//            var customers = await _customerRepository.GetAllAsync();
//            //Ok produces a status 200 HTTP code
//            //provide the full list of customers. 
//            return Ok(customers);
//        }


//        //GET /Customers/id
//        [HttpGet("{id}")]
//        public async Task<ActionResult<Customer>> GetById(int id)
//        {
//            //search the customers list for the customer who matches the passed in ID. 
//            var customer = await _customerRepository.GetByIdAsync(id);
//            //if no customer was found
//            if (customer == null)
//            {
//                return NotFound(); //returns 404
//            }
//            //if not a 404, then it is found
//            //send OK (200) + customer as JSON representation
//            return Ok(customer);
//        }

//        [HttpPost]
//        public async Task<ActionResult<Customer>> Create([FromBody] Customer newCustomer)
//        {
//            await _customerRepository.AddAsync(newCustomer);
//            await _customerRepository.SaveChangesAsync();

//            //returns a 201 with the new customer retrieved using GetById
//            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);

//        }


//    }
//}
