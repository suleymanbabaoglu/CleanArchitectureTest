using AutoMapper;
using CAT.Application.Contracts.Caching;
using CAT.Application.Contracts.Persistence;
using CAT.Application.Contracts.ServiceBus;
using CAT.Application.Features.Categories.Dto;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.Dto;
using CAT.Application.Features.Products.UpdateStockUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using CAT.Domain.Entities;
using CAT.Domain.Events;
using CAT.Domain.Exceptions;
using FluentValidation;
using FluentValidation.Results;
using System.Net;

namespace CAT.Application.Features.Products
{
    public class ProductService(IProductRepository productRepository, IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService, IServiceBus serviceBus, IValidator<CreateProductRequest> createValidator, IValidator<UpdateProductRequest> updateValidator) : IProductService
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly ICacheService _cacheService = cacheService;
        private readonly IServiceBus _serviceBus = serviceBus;
        private readonly IValidator<CreateProductRequest> _createProductValidator = createValidator;
        private readonly IValidator<UpdateProductRequest> _updateProductValidator = updateValidator;

        private const string ProductListCacheKey = "ProductListCacheKey";

        public async Task<ServiceResult<CreateProductResponse>> CreateAsync(CreateProductRequest createRequest)
        {
            var validateResult = await _createProductValidator.ValidateAsync(createRequest);

            if (!validateResult.IsValid)
            {
                return ServiceResult<CreateProductResponse>.Fail(GetErrorMessages(validateResult));
            }

            var anyProductWithSameName = await _productRepository.AnyAsync(p => p.Name == createRequest.Name);

            if (anyProductWithSameName)
            {
                return ServiceResult<CreateProductResponse>.Fail($"Product with name '{createRequest.Name}' already exists.", HttpStatusCode.Conflict);
            }

            var product = _mapper.Map<Product>(createRequest);
            await _productRepository.AddAsync(product);
            await _unitOfWork.SaveChangesAsync();
            await ClearProductListCacheAsync();
            await _serviceBus.PublishAsync(new ProductAddedEvent(product.Id, product.Name, product.Price));

            return ServiceResult<CreateProductResponse>.SuccessAsCreated(new CreateProductResponse(product.Id), $"/api/products/{product.Id}");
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

            await ClearProductListCacheAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult<List<ProductDto>>> GetAllListAsync(CancellationToken ct)
        {
            var cachedProducts = await _cacheService.GetAsync<List<ProductDto>>(ProductListCacheKey, ct);
            if (cachedProducts is not null)
            {
                return ServiceResult<List<ProductDto>>.Success(cachedProducts);
            }

            var products = await _productRepository.GetAllAsync(ct);
            var productDtos = _mapper.Map<List<ProductDto>>(products);

            await _cacheService.AddAsync(ProductListCacheKey, productDtos, ct, TimeSpan.FromMinutes(10));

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

        public async Task<ServiceResult<List<ProductDto>>> GetPagedListAsync(int page, int pageSize, CancellationToken ct)
        {
            var products = await _productRepository.GetAllPagedAsync(page, pageSize, ct);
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

        public async Task<ServiceResult> UpdateAsync(Guid id, UpdateProductRequest updateRequest)
        {
            var validateResult = await _updateProductValidator.ValidateAsync(updateRequest);

            if (!validateResult.IsValid)
            {
                return ServiceResult.Fail(GetErrorMessages(validateResult));
            }

            if (!await _productRepository.AnyAsync(id))
            {
                return ServiceResult.Fail($"Product with id '{id}' not found.", HttpStatusCode.NotFound);
            }

            var isProductNameExists = await _productRepository.AnyAsync(p => p.Name == updateRequest.Name && p.Id != id);

            if (isProductNameExists)
            {
                return ServiceResult.Fail("Product with the same name already exists.", HttpStatusCode.Conflict);
            }

            var product = _mapper.Map<Product>(updateRequest);
            product.Id = id;

            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            await ClearProductListCacheAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> UpdateStockAsync(Guid id, UpdateStockRequest updateStockRequest)
        {
            if (updateStockRequest.Quantity < 0) return ServiceResult.Fail("Quantity should be 0 or greater than 0");

            var product = await _productRepository.GetByIdAsync(id);

            if (product is null)
            {
                return ServiceResult.Fail($"Product with id '{id}' not found.", HttpStatusCode.NotFound);
            }

            product.SetStock(updateStockRequest.Quantity);

            _productRepository.Update(product);
            await _unitOfWork.SaveChangesAsync();

            await ClearProductListCacheAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> IncreaseStockAsync(Guid id, int quantity)
        {
            if (quantity <= 0) return ServiceResult.Fail("Quantity should be greater than 0");

            var product = await _productRepository.GetByIdAsync(id);

            if (product is null) return ServiceResult.Fail("Product not found", HttpStatusCode.NotFound);

            product.IncreaseStock(quantity);

            _productRepository.Update(product);

            await _unitOfWork.SaveChangesAsync();

            await ClearProductListCacheAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        public async Task<ServiceResult> DecreaseStockAsync(Guid id, int quantity)
        {
            if (quantity <= 0) return ServiceResult.Fail("Quantity should be greater than 0");

            var product = await _productRepository.GetByIdAsync(id);

            if (product is null) return ServiceResult.Fail("Product not found", HttpStatusCode.NotFound);

            try
            {
                product.DecreaseStock(quantity);
            }
            catch (InsufficientStockException ex)
            {
                return ServiceResult.Fail(ex.Message, HttpStatusCode.Conflict);
            }

            _productRepository.Update(product);

            await _unitOfWork.SaveChangesAsync();

            await ClearProductListCacheAsync();

            return ServiceResult.Success(HttpStatusCode.NoContent);
        }

        private static List<string> GetErrorMessages(ValidationResult result) =>
            result.Errors.Select(e => e.ErrorMessage).ToList();

        private Task ClearProductListCacheAsync() => _cacheService.RemoveAsync(ProductListCacheKey, CancellationToken.None);
    }
}
