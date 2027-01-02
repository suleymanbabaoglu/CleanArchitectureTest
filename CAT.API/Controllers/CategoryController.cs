using CAT.Application.Features.Categories;
using CAT.Application.Features.Categories.CreateUseCase;
using CAT.Application.Features.Categories.UpdateUseCase;
using Microsoft.AspNetCore.Mvc;

namespace CAT.API.Controllers
{
    public class CategoryController(ICategoryService categoryService) : CustomBaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetCategories(CancellationToken cancellationToken) => CreateActionResult(await categoryService.GetAllListAsync(cancellationToken));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoryById(Guid id) => CreateActionResult(await categoryService.GetByIdAsync(id));

        [HttpGet("products")]
        public async Task<IActionResult> GetCategoriesWithProducts() => CreateActionResult(await categoryService.GetCategoryWithProductsAsync());

        [HttpGet("{id}/products")]
        public async Task<IActionResult> GetCategoryWithProductsById(Guid id) => CreateActionResult(await categoryService.GetCategoryWithProductsAsync(id));

        [HttpPost]
        public async Task<IActionResult> CreateCategory(CreateCategoryRequest createRequest) => CreateActionResult(await categoryService.CreateAsync(createRequest));

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(Guid id, UpdateCategoryRequest updateRequest) => CreateActionResult(await categoryService.UpdateAsync(id, updateRequest));

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(Guid id) => CreateActionResult(await categoryService.DeleteAsync(id));

    }
}
