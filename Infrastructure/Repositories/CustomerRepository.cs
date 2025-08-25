using Application.Dtos;
using Domain.IRepositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _dbcontext;
        public CustomerRepository(ApplicationDbContext dbContext) 
        {
            _dbcontext = dbContext;     
        }
        public async Task<List<CustomerDto>> GetAllCustomers()
        {
            return await _dbcontext.Customers
                                             .Select(c => new CustomerDto
                                             {
                                                 Id = c.Id,
                                                 Name = c.CustomerName
                                             }).AsNoTracking().ToListAsync();
        }
    }
}
