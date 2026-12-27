using CAT.Application.Features.Categories;
using CAT.Application.Features.Products;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;


namespace CAT.Application.Extensions
{
    public static class ApplicationExtensions
    {
        public static IServiceCollection AddApplicationExt(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ICategoryService, CategoryService>();

            services.AddValidatorsFromAssemblyContaining<CreateProductRequestValidator>();
            services.AddValidatorsFromAssemblyContaining<UpdateProductRequestValidator>();

            services.AddAutoMapper(cfg => { cfg.AddProfile<ProductMappingProfile>(); cfg.AddProfile<CategoryMappingProfile>(); });

            return services;
        }
    }
}
