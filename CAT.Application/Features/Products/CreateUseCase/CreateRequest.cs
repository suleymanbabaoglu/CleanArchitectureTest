namespace CAT.Application.Features.Products.CreateUseCase;

public record CreateRequest(string Name, decimal Price, int Stock, Guid CategoryId);
