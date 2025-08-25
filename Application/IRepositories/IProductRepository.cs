namespace Domain.IRepositories
{
    public interface IProductRepository
    {
        Task<List<Product>> GetAllProducts();    
    }
}
