using CAT.Domain.Entities;

namespace CAT.Application.Contracts.Persistence
{
    public interface ICategoryRepository : IGenericRepository<Category, Guid>
    {
        Task<Category?> GetCategoryWithProductsAsync(Guid id);
        Task<List<Category>> GetCategoryWithProductsAsync();
    }
}
