using CAT.Application.Contracts.Persistence;
using CAT.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CAT.Persistence.Categories
{
    public class CategoryRepository(CATDbContext context) : GenericRepository<Category, Guid>(context), ICategoryRepository
    {
        public Task<Category?> GetCategoryWithProductsAsync(Guid id) => Context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

        public Task<List<Category>> GetCategoryWithProductsAsync() => Context.Categories.Include(c => c.Products).ToListAsync();
    }
}
