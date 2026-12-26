using CAT.Application.Features.Products;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.UpdateStockUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using Microsoft.AspNetCore.Mvc;

namespace CAT.API.Controllers
{
    public class ProductController(IProductService productService) : CustomBaseController
    {
        [HttpGet]
        public async Task<IActionResult> GetAll() => CreateActionResult(await productService.GetAllListAsync());

        [HttpGet("{page:int}/{pageSize:int}")]
        public async Task<IActionResult> GetProducts(int page, int pageSize) => CreateActionResult(await productService.GetPagedListAsync(page, pageSize));

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id) => CreateActionResult(await productService.GetByIdAsync(id));

        [HttpPost]
        public async Task<IActionResult> Create(CreateProductRequest createRequest) => CreateActionResult(await productService.CreateAsync(createRequest));

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateProductRequest updateRequest) => CreateActionResult(await productService.UpdateAsync(id, updateRequest));

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(Guid id, UpdateStockRequest updateStockRequest) => CreateActionResult(await productService.UpdateStockAsync(id, updateStockRequest));

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id) => CreateActionResult(await productService.DeleteAsync(id));
    }
}
