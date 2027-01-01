using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.Dto;
using CAT.Application.Features.Products.UpdateStockUseCase;
using CAT.Application.Features.Products.UpdateUseCase;

namespace CAT.Application.Features.Products
{
    public interface IProductService
    {
        Task<ServiceResult<List<ProductDto>>> GetTopPriceProductsAsync(int count);
        Task<ServiceResult<ProductDto?>> GetByIdAsync(Guid id);
        Task<ServiceResult<List<ProductDto>>> GetAllListAsync(CancellationToken ct);
        Task<ServiceResult<List<ProductDto>>> GetPagedListAsync(int page, int pageSize, CancellationToken ct);
        Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest createRequest);
        Task<ServiceResult> UpdateAsync(Guid id, UpdateProductRequest updateRequest);
        Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest updateStockRequest);
        Task<ServiceResult> IncreaseStockAsync(Guid id, int quantity);
        Task<ServiceResult> DecreaseStockAsync(Guid id, int quantity);
        Task<ServiceResult> DeleteAsync(Guid id);        
    }
}
