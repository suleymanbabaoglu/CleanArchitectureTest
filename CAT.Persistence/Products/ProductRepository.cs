using CAT.Application.Contracts.Persistence;
using CAT.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAT.Persistence.Products
{
    public class ProductRepository(CATDbContext context) : GenericRepository<Product, Guid>(context), IProductRepository
    {
        public Task<List<Product>> GetTopPriceProductsAsync(int count) => Context.Products.OrderByDescending(p => p.Price).Take(count).ToListAsync();
    }
}
