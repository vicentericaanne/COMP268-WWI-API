using DemoWebAPI.Data.DTOs;
using DemoWebAPI.Models;
using DemoWebAPI.Repositories;
using DemoWebAPI.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DemoWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        //private in-memory data, sourced from customers.json and converted to C# Objects. 
        //       private static readonly List<Customer> customers = new()
        //{
        //    new Customer { Id = 1, Name = "Bedecs Anna", City = "Seattle", PhoneNumber = "206-555-0101" },
        //    new Customer { Id = 2, Name = "Gratacos Solsona Antonio", City = "Boston", PhoneNumber = "617-555-0202" },
        //    new Customer { Id = 3, Name = "Axen Thomas", City = "Los Angeles", PhoneNumber = "310-555-0303" },
        //    new Customer { Id = 4, Name = "Lee Christina", City = "New York", PhoneNumber = "212-555-0404" },
        //    new Customer { Id = 5, Name = "O’Donnell Martin", City = "Minneapolis", PhoneNumber = "612-555-0505" },
        //    new Customer { Id = 6, Name = "Pérez-Olaeta Francisco", City = "Milwaukee", PhoneNumber = "414-555-0606" },
        //    new Customer { Id = 7, Name = "Xie Ming-Yang", City = "Boise", PhoneNumber = "208-555-0707" },
        //    new Customer { Id = 8, Name = "Andersen Elizabeth", City = "Portland", PhoneNumber = "503-555-0808" },
        //    new Customer { Id = 9, Name = "Mortensen Sven", City = "Salt Lake City", PhoneNumber = "801-555-0909" },
        //    new Customer { Id = 10, Name = "Wacker Roland", City = "Chicago", PhoneNumber = "312-555-1111" },
        //    new Customer { Id = 11, Name = "Krschne Peter", City = "Miami", PhoneNumber = "305-555-1212" },
        //    new Customer { Id = 12, Name = "Edwards John", City = "Las Vegas", PhoneNumber = "702-555-1313" },
        //    new Customer { Id = 13, Name = "Ludick Andre", City = "Memphis", PhoneNumber = "901-555-1414" },
        //    new Customer { Id = 14, Name = "Grilo Carlos", City = "Denver", PhoneNumber = "303-555-1515" },
        //    new Customer { Id = 15, Name = "Kupkova Helena", City = "Honolulu", PhoneNumber = "808-555-1616" },
        //    new Customer { Id = 16, Name = "Goldschmidt Daniel", City = "San Francisco", PhoneNumber = "415-555-1717" },
        //    new Customer { Id = 17, Name = "Bagel Jean", City = "Seattle", PhoneNumber = "206-555-1818" },
        //    new Customer { Id = 18, Name = "Autier Miconi Catherine", City = "Boston", PhoneNumber = "617-555-1919" },
        //    new Customer { Id = 19, Name = "Eggerer Alexander", City = "Los Angeles", PhoneNumber = "310-555-2020" },
        //    new Customer { Id = 20, Name = "Li George", City = "New York", PhoneNumber = "212-555-2121" }
        //};

        ////GET /Customers
        //[HttpGet]
        //public ActionResult<IEnumerable<Customer>> GetAll()
        //{
        //    //Ok produces a status 200 HTTP code
        //    //provide the full list of customers. 
        //    return Ok(customers);
        //}

        ////GET /Customers/id
        //[HttpGet("{id}")]
        //public ActionResult<Customer> GetById(int id)
        //{
        //    //search the customers list for the customer who matches the passed in ID. 
        //    var customer = customers.FirstOrDefault(c => c.Id == id);
        //    //if no customer was found
        //    if (customer == null)
        //    {
        //        return NotFound(); //returns 404
        //    }
        //    //if not a 404, then it is found
        //    //send OK (200) + customer as JSON representation
        //    return Ok(customer);
        //}

        //private readonly ICustomerRepository _customerRepository;

        //public CustomersController(ICustomerRepository repository)
        //{

        //    _customerRepository = repository;

        //}

        private readonly ICustomerService _service;

        public CustomersController(ICustomerService service)
        {
            _service = service;
        }


        ////GET /Customers
        //[HttpGet]
        //public async Task<ActionResult<IEnumerable<Customer>>> GetAll()
        //{
        //    var customers = await _customerRepository.GetAllAsync();
        //    //Ok produces a status 200 HTTP code
        //    //provide the full list of customers. 
        //    return Ok(customers);
        //}

        ////GET /Customers/id
        //[HttpGet("{id}")]
        //public async Task<ActionResult<Customer>> GetById(int id)
        //{
        //    //search the customers list for the customer who matches the passed in ID. 
        //    var customer = await _customerRepository.GetByIdAsync(id);
        //    //if no customer was found
        //    if (customer == null)
        //    {
        //        return NotFound(); //returns 404
        //    }
        //    //if not a 404, then it is found
        //    //send OK (200) + customer as JSON representation
        //    return Ok(customer);
        //}

        //[HttpPost]
        //public async Task<ActionResult<Customer>> Create([FromBody] Customer newCustomer)
        //{
        //    await _customerRepository.AddAsync(newCustomer);
        //    await _customerRepository.SaveChangesAsync();

        //    return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        //}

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
            //Call the service to add the new customer, nothing is returned as a result
            await _service.AddAsync(newCustomer);

            //returns a 201 with the new customer retrieved using GetById
            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }


    }
}
