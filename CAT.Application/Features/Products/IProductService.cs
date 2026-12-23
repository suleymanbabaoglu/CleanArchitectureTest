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
        Task<ServiceResult<List<ProductDto>>> GetAllListAsync();
        Task<ServiceResult<List<ProductDto>>> GetPagedListAsync(int page, int pageSize);
        Task<ServiceResult<CreateResponse>> CreateAsync(CreateRequest createRequest);
        Task<ServiceResult> UpdateAsync(Guid id, UpdateRequest updateRequest);
        Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest updateStockRequest);
        Task<ServiceResult> DeleteAsync(Guid id);        
    }
}
