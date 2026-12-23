using CAT.Application.Features.Categories.CreateUseCase;
using CAT.Application.Features.Categories.Dto;
using CAT.Application.Features.Categories.UpdateUseCase;

namespace CAT.Application.Features.Categories
{
    public interface ICategoryService
    {
        Task<ServiceResult<CategoryWithProductsDto>> GetCategoryWithProductsAsync(Guid categoryId);
        Task<ServiceResult<List<CategoryWithProductsDto>>> GetCategoryWithProductsAsync();
        Task<ServiceResult<List<CategoryDto>>> GetAllListAsync();
        Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid categoryId);
        Task<ServiceResult<Guid>> CreateAsync(CreateRequest createRequest);
        Task<ServiceResult> UpdateAsync(Guid categoryId, UpdateRequest updateRequest);
        Task<ServiceResult> DeleteAsync(Guid categoryId);
    }
}
