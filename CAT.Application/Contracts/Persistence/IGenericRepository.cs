using System.Linq.Expressions;
namespace CAT.Application.Contracts.Persistence
{
    public interface IGenericRepository<T, TId> where T : class where TId : struct
    {
        Task<bool> AnyAsync(TId id);
        Task<List<T>> GetAllAsync(CancellationToken ct);
        Task<List<T>> GetAllPagedAsync(int page, int pageSize, CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);
        ValueTask<T?> GetByIdAsync(Guid id);
        ValueTask AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}
