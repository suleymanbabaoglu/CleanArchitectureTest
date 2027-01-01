using AutoMapper;
using CAT.Application.Contracts.Caching;
using CAT.Application.Contracts.Persistence;
using CAT.Application.Contracts.ServiceBus;
using CAT.Application.Features.Categories.Dto;
using CAT.Application.Features.Products;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.Dto;
using CAT.Application.Features.Products.UpdateStockUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using CAT.Domain.Entities;
using NSubstitute;
using System.Net;

namespace CAT.Application.Tests.Features.Products;

public class ProductServiceTests
{
    private const string ProductListCacheKey = "ProductListCacheKey";

    private readonly IProductRepository _repository = Substitute.For<IProductRepository>();
    private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
    private readonly IMapper _mapper = Substitute.For<IMapper>();
    private readonly ICacheService _cacheService = Substitute.For<ICacheService>();
    private readonly IServiceBus _bus = Substitute.For<IServiceBus>();
    private readonly ProductService _sut;

    public ProductServiceTests()
    {
        _sut = new ProductService(_repository, _unitOfWork, _mapper, _cacheService, _bus, new CreateProductRequestValidator(_repository), new UpdateProductRequestValidator());
    }

    private static Product CreateProduct(int stock)
    {
        var product = new Product { Id = Guid.NewGuid(), Name = "Product1", Price = 100m };
        product.SetStock(stock);
        return product;
    }

    [Fact]
    public async Task CreateAsync_WhenRequestIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var request = new CreateProductRequest("Keyboard", -5m, 10, Guid.NewGuid());
        _mapper.Map<Product>(request).Returns(CreateProduct(10));

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        await _unitOfWork.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsEmpty_ReturnsNameError()
    {
        var request = new CreateProductRequest("", 100, 20, Guid.NewGuid());
        var result = await _sut.CreateAsync(request);

        Assert.Contains("Name is required.", result.ErrorMessages);
    }

    [Fact]
    public async Task UpdateStockAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange 
        var id = Guid.NewGuid();

        _repository.GetByIdAsync(id).Returns((Product?)null);

        //Act 
        var result = await _sut.UpdateStockAsync(id, new UpdateStockRequest(id, 10));

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }

    [Fact]
    public async Task UpdateStockAsync_WhenProductExists_RemovesProductListFromCache()
    {
        // Arrange
        var product = CreateProduct(10);
        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.UpdateStockAsync(product.Id, new UpdateStockRequest(product.Id, 10));

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateStockAsync_WhenQuantityIsNegative_ReturnsBadRequest()
    {
        // Arrange 
        var product = CreateProduct(10);
        var updateStockRequest = new UpdateStockRequest(product.Id, -1);
        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.UpdateStockAsync(product.Id, updateStockRequest);

        // Assert
        Assert.Equal(10, product.Stock);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
    }

    [Fact]
    public async Task UpdateStockAsync_WhenQuantityIsZero_SetsStockToZero()
    {
        // Arrange 
        var product = CreateProduct(10);
        var updateStockRequest = new UpdateStockRequest(product.Id, 0);
        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.UpdateStockAsync(product.Id, updateStockRequest);

        // Assert 
        Assert.Equal(0, product.Stock);
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        await _unitOfWork.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task CreateAsync_WhenNameIsUnique_RemovesProductListFromCache()
    {
        // Arrange
        var request = new CreateProductRequest("Keyboard", 100m, 10, Guid.NewGuid());
        var product = CreateProduct(10);
        _mapper.Map<Product>(request).Returns(product);

        // Act
        var result = await _sut.CreateAsync(request);

        // Assert        
        Assert.Equal(HttpStatusCode.Created, result.Status);
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenNameIsUnique_RemovesProductListFromCache()
    {
        // Arrange
        var request = new UpdateProductRequest("Keyboard", 100m, 10, Guid.NewGuid());
        var product = CreateProduct(10);
        _mapper.Map<Product>(request).Returns(product);
        _repository.AnyAsync(product.Id).Returns(true);

        // Act
        var result = await _sut.UpdateAsync(product.Id, request);

        // Assert        
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task UpdateAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        // Arrange 
        var id = Guid.NewGuid();
        var request = new UpdateProductRequest("Keyboard", 100m, 40, Guid.NewGuid());
        _mapper.Map<Product>(request).Returns(new Product { Name = request.Name });
        _repository.AnyAsync(id).Returns(false);

        // Act
        var result = await _sut.UpdateAsync(id, request);

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }

    [Fact]
    public async Task UpdateAsync_WhenRequestIsInvalid_ReturnsBadRequest()
    {
        // Arrange
        var id = Guid.NewGuid();
        var request = new UpdateProductRequest("Keyboard", -5m, 10, Guid.NewGuid());
        _mapper.Map<Product>(request).Returns(new Product { Name = request.Name });
        _repository.AnyAsync(id).Returns(true);

        // Act
        var result = await _sut.UpdateAsync(id, request);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
        await _unitOfWork.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task DeleteAsync_WhenProductExists_RemovesProductListFromCache()
    {
        // Arrange
        var product = CreateProduct(10);
        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.DeleteAsync(product.Id);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task IncreaseStockAsync_WhenProductExists_AddsQuantityToStock()
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.IncreaseStockAsync(product.Id, 5);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        Assert.Equal(15, product.Stock);
        _repository.Received(1).Update(product);
        await _unitOfWork.Received(1).SaveChangesAsync();

    }

    [Fact]
    public async Task IncreaseStockAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var id = Guid.NewGuid();

        _repository.GetByIdAsync(id).Returns((Product?)null);

        var result = await _sut.IncreaseStockAsync(id, 5);

        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task IncreaseStockAsync_WhenQuantityIsNotPositive_ReturnsBadRequest(int quantity)
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.IncreaseStockAsync(product.Id, quantity);

        // Assert
        Assert.Equal(10, product.Stock);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
    }

    [Fact]
    public async Task IncreaseStockAsync_WhenProductExists_RemovesProductListFromCache()
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act 
        await _sut.IncreaseStockAsync(product.Id, 5);

        // Assert  
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DecreaseStockAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var id = Guid.NewGuid();

        _repository.GetByIdAsync(id).Returns((Product?)null);

        var result = await _sut.DecreaseStockAsync(id, 5);

        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task DecreaseStockAsync_WhenQuantityIsNotPositive_ReturnsBadRequest(int quantity)
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.DecreaseStockAsync(product.Id, quantity);

        // Assert
        Assert.Equal(10, product.Stock);
        Assert.Equal(HttpStatusCode.BadRequest, result.Status);
    }

    [Fact]
    public async Task DecreaseStockAsync_WhenProductExists_RemovesProductListFromCache()
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act 
        await _sut.DecreaseStockAsync(product.Id, 5);

        // Assert  
        await _cacheService.Received(1).RemoveAsync(ProductListCacheKey, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DecreaseStockAsync_WhenProductExists_SubtractsQuantityFromStock()
    {
        // Arrange 
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.DecreaseStockAsync(product.Id, 5);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
        Assert.Equal(5, product.Stock);
        _repository.Received(1).Update(product);
        await _unitOfWork.Received(1).SaveChangesAsync();

    }

    [Fact]
    public async Task DecreaseStockAsync_WhenQuantityExceedsStock_ReturnsConflict()
    {
        //Arrange
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.DecreaseStockAsync(product.Id, 11);

        // Assert
        Assert.Equal(10, product.Stock);
        Assert.Equal(HttpStatusCode.Conflict, result.Status);
    }

    [Fact]
    public async Task DecreaseStockAsync_WhenQuantityEqualsStock_SetsStockToZero()
    {
        //Arrange
        var product = CreateProduct(10);

        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act
        var result = await _sut.DecreaseStockAsync(product.Id, 10);

        // Assert
        Assert.Equal(0, product.Stock);
        Assert.Equal(HttpStatusCode.NoContent, result.Status);
    }

    [Fact]
    public async Task IncreaseStockAsync_WhenResultOverflows_ThrowsAndDoesNotSave()
    {
        //Arrange
        var product = CreateProduct(int.MaxValue);
        _repository.GetByIdAsync(product.Id).Returns(product);

        // Act & Assert
        await Assert.ThrowsAsync<OverflowException>(() => _sut.IncreaseStockAsync(product.Id, 1));
        await _unitOfWork.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task GetAllListAsync_WhenCacheReadReturnsNull_ReadsFromRepository()
    {
        _cacheService.IsAddedAsync("ProductListCacheKey", Arg.Any<CancellationToken>()).Returns(true);
        // Arrange
        var dtos = new List<ProductDto>();
        _cacheService.GetAsync<List<ProductDto>>("ProductListCacheKey", Arg.Any<CancellationToken>())
            .Returns((List<ProductDto>?)null);
        _mapper.Map<List<ProductDto>>(Arg.Any<object>()).Returns(dtos);

        // Act
        var result = await _sut.GetAllListAsync(CancellationToken.None);

        // Assert
        Assert.Same(dtos, result.Data);
    }

    [Fact]
    public async Task GetAllListAsync_WhenCacheHasList_ReturnsCachedListWithoutReadingRepository()
    {
        _cacheService.IsAddedAsync("ProductListCacheKey", Arg.Any<CancellationToken>()).Returns(true);
        var cached = new List<ProductDto> {
            new (Guid.NewGuid(), "Product1", 10, 5, Guid.NewGuid()),
            new (Guid.NewGuid(), "Product2", 10, 5, Guid.NewGuid()),
            new (Guid.NewGuid(), "Product3", 10, 5, Guid.NewGuid()),
            new (Guid.NewGuid(), "Product4", 10, 5, Guid.NewGuid()),
            new (Guid.NewGuid(), "Product5", 10, 5, Guid.NewGuid()),
        };
        // Arrange
        var dtos = new List<ProductDto>();
        _cacheService.GetAsync<List<ProductDto>>("ProductListCacheKey", Arg.Any<CancellationToken>())
            .Returns(cached);
        _mapper.Map<List<ProductDto>>(Arg.Any<object>()).Returns(dtos);

        // Act
        var result = await _sut.GetAllListAsync(CancellationToken.None);

        // Assert
        Assert.Same(cached, result.Data);
        await _repository.DidNotReceive().GetAllAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetAllListAsync_WhenCacheHasList_PassesTokenToCacheRead()
    {
        // Arrange 
        _cacheService.GetAsync<List<ProductDto>>("ProductListCacheKey", Arg.Any<CancellationToken>())
     .Returns(new List<ProductDto>());
        using var cts = new CancellationTokenSource();

        // Act
        var result = await _sut.GetAllListAsync(cts.Token);

        // Assert
        Assert.Equal(HttpStatusCode.OK, result.Status);
        await _cacheService.Received(1).GetAsync<List<ProductDto>>("ProductListCacheKey", cts.Token);
    }

    [Fact]
    public async Task GetAllListAsync_WhenCacheHasNoList_PassesTokenToRepositoryAndCacheWrite()
    {
        // Arrange 
        _cacheService.GetAsync<List<ProductDto>>("ProductListCacheKey", Arg.Any<CancellationToken>())
     .Returns((List<ProductDto>?)null);
        using var cts = new CancellationTokenSource();

        // Act
        var result = await _sut.GetAllListAsync(cts.Token);

        // Assert
        Assert.Equal(HttpStatusCode.OK, result.Status);
        await _repository.Received(1).GetAllAsync(cts.Token);
        await _cacheService.Received(1).AddAsync("ProductListCacheKey", Arg.Any<List<ProductDto>>(), cts.Token, Arg.Any<TimeSpan>());
    }
}
