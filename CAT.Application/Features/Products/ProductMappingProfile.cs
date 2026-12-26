using AutoMapper;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.Dto;
using CAT.Application.Features.Products.UpdateUseCase;
using CAT.Domain.Entities;

namespace CAT.Application.Features.Products
{
    public class ProductMappingProfile : Profile
    {
        public ProductMappingProfile()
        {
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<CreateProductRequest, Product>().ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));
            CreateMap<UpdateProductRequest, Product>().ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.ToLowerInvariant()));
        }
    }
}
