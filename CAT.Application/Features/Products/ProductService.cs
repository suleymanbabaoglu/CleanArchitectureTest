using AutoMapper;
using CAT.Application.Contracts.Persistence;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.Dto;
using CAT.Application.Features.Products.UpdateStockUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using CAT.Domain.Entities;
using System.Net;

namespace CAT.Application.Features.Products
{
    public class ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork, IMapper mapper) : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public async Task<ServiceResult<CreateResponse>> CreateAsync(CreateRequest createRequest)
        {
            var anyProductWithSameName = await _productRepository.AnyAsync(p => p.Name == createRequest.Name);

            if (anyProductWithSameName)
            {
                return ServiceResult<CreateResponse>.Fail($"Product with name '{createRequest.Name}' already exists.", HttpStatusCode.Conflict);
            }

            var product = _mapper.Map<Product>(createRequest);
            await _unitOfWork.SaveChangesAsync();
            return ServiceResult<CreateResponse>.SuccessAsCreated(new CreateResponse(product.Id), $"/api/products/{product.Id}");
        }

        public async Task<ServiceResult> DeleteAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult.Fail($"Product with id '{id}' not found.", HttpStatusCode.NotFound);
            }

            _productRepository.Delete(product);
            await _unitOfWork.SaveChangesAsync();
            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetAllListAsync()
        {
            var products = await _productRepository.GetAllAsync();
            var productDtos = _mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productDtos);
        }

        public async Task<ServiceResult<ProductDto?>> GetByIdAsync(Guid id)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult<ProductDto?>.Fail($"Product with id '{id}' not found.", HttpStatusCode.NotFound);
            }

            var productDto = _mapper.Map<ProductDto>(product);
            return ServiceResult<ProductDto?>.Success(productDto);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetPagedListAsync(int page, int pageSize)
        {
            var products = await _productRepository.GetAllPagedAsync(page, pageSize);
            var productDtos = _mapper.Map<List<ProductDto>>(products);

            return ServiceResult<List<ProductDto>>.Success(productDtos);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetTopPriceProductsAsync(int count)
        {
            var products = await _productRepository.GetTopPriceProductsAsync(count);

            var productDtos = _mapper.Map<List<ProductDto>>(products);

            return new ServiceResult<List<ProductDto>>
            {
                Data = productDtos
            };
        }

        public async Task<ServiceResult> UpdateAsync(Guid id, UpdateRequest updateRequest)
        {
            var isProductNameExists = await _productRepository.AnyAsync(p => p.Name == updateRequest.Name && p.Id != id);

            if (isProductNameExists)
            {
                return ServiceResult.Fail("Product with the same name already exists.", HttpStatusCode.Conflict);
            }

            var product = _mapper.Map<Product>(updateRequest);
            product.Id = id;

            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest updateStockRequest)
        {
            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult.Fail($"Product with id '{id}' not found.", HttpStatusCode.NotFound);
            }

            product.Stock = updateStockRequest.Quantity;

            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }
    }
}
