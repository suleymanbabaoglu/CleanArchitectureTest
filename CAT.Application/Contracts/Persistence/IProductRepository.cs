using CAT.Domain.Entities;

namespace CAT.Application.Contracts.Persistence
{
    public interface IProductRepository : IGenericRepository<Product, Guid>
    {
        public Task<List<Product>> GetTopPriceProductsAsync(int count);
    }
}
