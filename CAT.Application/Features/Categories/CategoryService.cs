using AutoMapper;
using CAT.Application.Contracts.Caching;
using CAT.Application.Contracts.Persistence;
using CAT.Application.Features.Categories.CreateUseCase;
using CAT.Application.Features.Categories.Dto;
using CAT.Application.Features.Categories.UpdateUseCase;
using CAT.Domain.Entities;
using System.Net;

namespace CAT.Application.Features.Categories
{
    public class CategoryService(ICategoryRepository categoryRepository, IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService) : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository = categoryRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly ICacheService _cacheService = cacheService;

        private const string CategoryListCacheKey = "CategoryListCacheKey";
        private Task<bool> ClearCategoryListCacheAsync() => _cacheService.RemoveAsync(CategoryListCacheKey, CancellationToken.None);

        public async Task<ServiceResult<Guid>> CreateAsync(CreateCategoryRequest createRequest)
        {
            var anyProductWithSameName = await _categoryRepository.AnyAsync(c => c.Name == createRequest.Name);

            if (anyProductWithSameName)
            {
                return ServiceResult<Guid>.Fail("A category with the same name already exists", HttpStatusCode.Conflict);
            }

            var category = _mapper.Map<Category>(createRequest);
            await _categoryRepository.AddAsync(category);
            await _unitOfWork.SaveChangesAsync();
            await ClearCategoryListCacheAsync();
            return ServiceResult<Guid>.SuccessAsCreated(category.Id, $"api/categories/{category.Id}");
        }

        public async Task<ServiceResult> DeleteAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);
            if (category is null)
            {
                return ServiceResult.Fail("Category not found", HttpStatusCode.NotFound);
            }

            _categoryRepository.Delete(category);
            await _unitOfWork.SaveChangesAsync();
            await ClearCategoryListCacheAsync();
            return ServiceResult.Success();
        }

        public async Task<ServiceResult<List<CategoryDto>>> GetAllListAsync(CancellationToken ct)
        {
            var cachedCategories = await _cacheService.GetAsync<List<CategoryDto>>(CategoryListCacheKey, ct);
            if (cachedCategories is not null)
            {
                return ServiceResult<List<CategoryDto>>.Success(cachedCategories);
            }

            var categories = await _categoryRepository.GetAllAsync(ct);
            var categoryDtos = _mapper.Map<List<CategoryDto>>(categories);

            await _cacheService.AddAsync(CategoryListCacheKey, categoryDtos, ct, TimeSpan.FromMinutes(10));

            return ServiceResult<List<CategoryDto>>.Success(categoryDtos);
        }

        public async Task<ServiceResult<CategoryDto>> GetByIdAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetByIdAsync(categoryId);

            if (category is null)
            {
                return ServiceResult<CategoryDto>.Fail("Category not found", HttpStatusCode.NotFound);
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);
            return ServiceResult<CategoryDto>.Success(categoryDto);
        }

        public async Task<ServiceResult<CategoryWithProductsDto>> GetCategoryWithProductsAsync(Guid categoryId)
        {
            var category = await _categoryRepository.GetCategoryWithProductsAsync(categoryId);
            if (category is null)
            {
                return ServiceResult<CategoryWithProductsDto>.Fail("Category not found", HttpStatusCode.NotFound);
            }

            var categoryWithProducts = _mapper.Map<CategoryWithProductsDto>(category);
            return ServiceResult<CategoryWithProductsDto>.Success(categoryWithProducts);
        }

        public async Task<ServiceResult<List<CategoryWithProductsDto>>> GetCategoryWithProductsAsync()
        {
            var categories = await _categoryRepository.GetCategoryWithProductsAsync();
            var categoriesWithProducts = _mapper.Map<List<CategoryWithProductsDto>>(categories);

            return ServiceResult<List<CategoryWithProductsDto>>.Success(categoriesWithProducts);
        }

        public async Task<ServiceResult> UpdateAsync(Guid categoryId, UpdateCategoryRequest updateRequest)
        {
            var isCategoryExists = await _categoryRepository.AnyAsync(c => c.Id == categoryId);

            if (!isCategoryExists)
            {
                return ServiceResult.Fail("Category not found", HttpStatusCode.NotFound);
            }

            var anyCategoryWithSameName = await _categoryRepository.AnyAsync(c => c.Name == updateRequest.Name && c.Id != categoryId);

            if (anyCategoryWithSameName)
            {
                return ServiceResult.Fail("A category with the same name already exists", HttpStatusCode.Conflict);
            }

            var category = _mapper.Map<Category>(updateRequest);
            category.Id = categoryId;

            _categoryRepository.Update(category);
            await _unitOfWork.SaveChangesAsync();
            await ClearCategoryListCacheAsync();
            return ServiceResult.Success(HttpStatusCode.NoContent);
        }
    }
}
