using CAT.Application.Contracts.Persistence;

namespace CAT.Persistence
{
    public class UnitOfWork(CATDbContext context) : IUnitOfWork
    {
        public Task<int> SaveChangesAsync() => context.SaveChangesAsync();
    }
}
