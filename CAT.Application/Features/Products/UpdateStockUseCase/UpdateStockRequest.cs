namespace CAT.Application.Features.Products.UpdateStockUseCase;

public record UpdateStockRequest(Guid ProductId, int Quantity);
