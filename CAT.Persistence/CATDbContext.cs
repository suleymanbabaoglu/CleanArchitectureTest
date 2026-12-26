using CAT.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace CAT.Persistence
{
    public class CATDbContext(DbContextOptions<CATDbContext> options) : DbContext(options)
    {
        public DbSet<Product> Products { get; set; } = default!;
        public DbSet<Category> Categories { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(modelBuilder);
        }
    }
}
