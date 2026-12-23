using CAT.Application.Features.Products.Dto;

namespace CAT.Application.Features.Categories.Dto;

public record CategoryWithProductsDto(Guid Id, string Name, List<ProductDto> Products);
