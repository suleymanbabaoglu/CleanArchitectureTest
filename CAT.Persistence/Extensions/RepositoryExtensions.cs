using CAT.Application.Contracts.Persistence;
using CAT.Persistence.Categories;
using CAT.Persistence.Interceptors;
using CAT.Persistence.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CAT.Persistence.Extensions
{
    public static class RepositoryExtensions
    {
        public static IServiceCollection AddPersistenceExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<CATDbContext>(options =>
            {
                var connectionString = configuration.GetConnectionString("SqlServer");
                options.UseSqlServer(connectionString, sqlServerOptionsAction =>
                {
                    sqlServerOptionsAction.MigrationsAssembly(typeof(PersistenceAssembly).Assembly.FullName);
                });

                options.AddInterceptors(new AuditDbContextInterceptor());
            });

            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped(typeof(IGenericRepository<,>), typeof(GenericRepository<,>));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}
