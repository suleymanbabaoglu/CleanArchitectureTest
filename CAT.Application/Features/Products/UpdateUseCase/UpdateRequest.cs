namespace CAT.Application.Features.Products.UpdateUseCase;

public record UpdateRequest(string Name, decimal Price, int Stock, Guid CategoryId);

