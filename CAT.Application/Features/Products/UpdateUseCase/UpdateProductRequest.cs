namespace CAT.Application.Features.Products.UpdateUseCase;

public record UpdateProductRequest(string Name, decimal Price, int Stock, Guid CategoryId);

