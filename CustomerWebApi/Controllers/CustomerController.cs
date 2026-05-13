using Castle.Core.Resource;
using CustomerWebApi.Models;
using CustomerWebApi.Repositories;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json.Linq;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CustomerWebApi.Controllers
{
    [Route("api/customers")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ILogger<CustomerController> _logger;

        ////private static List<Customer> _customers = new List<Customer>();
        
        private readonly ICustomerRepository _repo;

        public CustomerController(ILogger <CustomerController> logger, ICustomerRepository repo)
        {
            _logger = logger;
            _repo = repo;
        }


        // GET: api/<CustomerController>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Customer>>> Get()
        {
            ////_logger.LogInformation($"Customer List of {_customers.Count.ToString()} customers");
            ////foreach (var cust in _customers)
            ////{
            ////    _logger.LogInformation($"Customer In List {cust.Id} {cust.Title} {cust.Forename} {cust.Surname} {cust.CreatedAt.ToString()}");
            ////}

            ////return Ok(_customers);

            var customers = await _repo.GetAllAsync();
            return Ok(customers);
        }

        // GET api/<CustomerController>/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Customer>> Get(int id)
        {
            ////Customer? selectedCustomer = null;
            //////Customer cust = new Customer { Id = id,  Title = "Mr", Forename = "John", Surname = "Smith", CreatedAt = DateTimeOffset.Now };
            ////foreach (var cust in _customers)
            ////{
            ////    if (cust.Id == id )
            ////    {
            ////        selectedCustomer = cust;
            ////        break;
            ////    }
            ////}

            ////if (selectedCustomer != null)
            ////{
            ////     return Ok(selectedCustomer);
            ////}
            ////else
            ////{
            ////    //return NotFound($"Customer with ID {id} was not found."); 
            ////    return NotFound(new ProblemDetails
            ////    {
            ////        Title = "Customer not found",
            ////        Detail = $"No customer exists with ID {id}",
            ////        Status = StatusCodes.Status404NotFound
            ////    });

            ////}
            
            /// Database imnplementation
            var customer = await _repo.GetByIdAsync(id);
            if (customer is null) return NotFound();
            return Ok(customer);

        }

        // POST api/<CustomerController>
        [HttpPost]
        ////public async Task<IActionResult> Post([FromBody] Customer newCustomer)
        public async Task<ActionResult<Customer>> Post(Customer newCustomer)
        {
            ////var index = _customers.FindIndex(c => c.Id == newCustomer.Id);
            ////if (index != -1)
            ////{
            ////    return Conflict(new ProblemDetails
            ////    {
            ////        Title = "Duplicate Customer Id",
            ////        Detail = $"A customer exists with ID {newCustomer.Id}",
            ////        Status = StatusCodes.Status409Conflict
            ////    });
            ////}
            ////else 
            ////{
            ////    _logger.LogInformation($"New Customer {newCustomer.Id} {newCustomer.Title} {newCustomer.Forename} {newCustomer.Surname} {newCustomer.CreatedAt.ToString()}");
            ////    _customers.Add(newCustomer);
            ////    return CreatedAtAction(nameof(Get), new { id = newCustomer.Id }, newCustomer);  
            ////}

            var created = await _repo.AddAsync(newCustomer);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        // PUT api/<CustomerController>/5
        [HttpPut()]
        public async Task<IActionResult> Put([FromBody] Customer updatedCustomer)
        {
            //var index = _customers.FindIndex(c => c.Id == updatedCustomer.Id);

            //if (index >= 0)
            //{
            //    _customers[index] = updatedCustomer;
            //    return Ok();
            //}
            //else
            //{
            //    //return NotFound($"Customer with ID {id} was not found."); 
            //    return NotFound(new ProblemDetails
            //    {
            //        Title = "Customer not found",
            //        Detail = $"No customer exists with ID {updatedCustomer.Id}",
            //        Status = StatusCodes.Status404NotFound
            //    });
            //}

            var existing = await _repo.GetByIdAsync(updatedCustomer.Id);
            if (existing is null) return NotFound();

            await _repo.UpdateAsync(updatedCustomer);
            return NoContent();
        }

        // DELETE api/<CustomerController>/5
        [HttpDelete("{id}")]
        public async Task<IActionResult>  Delete(int id)
        {
            ////var removed = _customers.RemoveAll(c => c.Id == id);

            ////if (removed > 0)
            ////{
            ////    return Ok();
            ////}
            ////else
            ////{
            ////    //return NotFound($"Customer with ID {id} was not found."); 
            ////    return NotFound(new ProblemDetails
            ////    {
            ////        Title = "Customer not found",
            ////        Detail = $"No customer exists with ID {id}",
            ////        Status = StatusCodes.Status404NotFound
            ////    });
            ////}
            var existing = await _repo.GetByIdAsync(id);
            if (existing is null) return NotFound();

            await _repo.DeleteAsync(id);
            return NoContent();

        }

        // DELETE api/<CustomerController>/
        [HttpDelete()]
        public async Task<IActionResult> Delete()
        {
            
            ////_customers.Clear();
            return Ok();
            
        }
    }
}
