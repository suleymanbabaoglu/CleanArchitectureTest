using CAT.Application.Features.Categories;
using CAT.Application.Features.Products;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace CAT.Application.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();

            services.AddAutoMapper(cfg => { cfg.AddProfile<ProductMappingProfile>(); cfg.AddProfile<CategoryMappingProfile>(); });

            return services;
        }
    }
}
