using Domain;
using Domain.IRepositories;
using Microsoft.AspNetCore.Mvc;

namespace ApplicationAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepository;    
        public ProductController(IProductRepository productRepository) 
        {
            _productRepository = productRepository; 
        }
        [HttpGet]
        public async Task<ActionResult<Product>> GetProducts()
        
        {
            var products = await _productRepository.GetAllProducts();
            if (products == null)
            {
                return NotFound();  
            }
            return Ok(products);    
        }
    }
}
