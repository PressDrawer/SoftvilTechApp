using Domain;
using Domain.IRepositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _dbcontext;
        public ProductRepository(ApplicationDbContext dbContext) 
        { 
            _dbcontext = dbContext;         
        }
        public async Task<List<Product>> GetAllProducts()
        {
            return await _dbcontext.Products.AsNoTracking().ToListAsync();
        }
    }
}
