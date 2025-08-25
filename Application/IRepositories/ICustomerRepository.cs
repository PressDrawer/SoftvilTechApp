using Application.Dtos;

namespace Domain.IRepositories
{
    public interface ICustomerRepository
    {
        Task<List<CustomerDto>> GetAllCustomers();
    }
}
