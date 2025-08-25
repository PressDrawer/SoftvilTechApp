using Application.Dtos;
using Domain.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerRepository _cusRepo;
        public CustomerController(ICustomerRepository cusRepo) 
        {
            _cusRepo = cusRepo;
        }
        [HttpGet]
        public async Task<ActionResult<List<CustomerDto>>> GetCustomersI()
        {
            var customers = await _cusRepo.GetAllCustomers(); 
            if(customers == null)
            {
                return NotFound();  
            }
            return Ok(customers);                                                       
        }
    }
}
