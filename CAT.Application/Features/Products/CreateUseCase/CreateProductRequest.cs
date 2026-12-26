namespace CAT.Application.Features.Products.CreateUseCase;

public record CreateProductRequest(string Name, decimal Price, int Stock, Guid CategoryId);
