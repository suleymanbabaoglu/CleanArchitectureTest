using AutoMapper;
using CAT.Application.Contracts.Caching;
using CAT.Application.Contracts.Persistence;
using CAT.Application.Features.Categories;
using CAT.Application.Features.Categories.CreateUseCase;
using CAT.Application.Features.Categories.Dto;
using CAT.Application.Features.Categories.UpdateUseCase;
using CAT.Domain.Entities;
using NSubstitute;
using System.Linq.Expressions;
using System.Net;

namespace CAT.Application.Tests.Features.Categories
{
    public class CategoryServiceTests
    {
        private readonly ICategoryRepository _repository = Substitute.For<ICategoryRepository>();
        private readonly IUnitOfWork _unitOfWork = Substitute.For<IUnitOfWork>();
        private readonly IMapper _mapper = Substitute.For<IMapper>();
        private readonly ICacheService _cacheService = Substitute.For<ICacheService>();
        private readonly CategoryService _sut;

        public CategoryServiceTests()
        {
            _sut = new CategoryService(_repository, _unitOfWork, _mapper, _cacheService);
        }

        private void SetupCategoryExists(bool exists) => _repository.AnyAsync(Arg.Any<Expression<Func<Category, bool>>>()).Returns(exists);

        // Runs the condition sent by the service against the given categories.
        private void SetupCategories(params Category[] categories) =>
            _repository.AnyAsync(Arg.Any<Expression<Func<Category, bool>>>())
                .Returns(call => categories.Any(call.Arg<Expression<Func<Category, bool>>>().Compile()));

        [Fact]
        public async Task UpdateAsync_WhenCategoryExists_SavesAndReturnsNoContent()
        {
            // Arrange
            var request = new UpdateCategoryRequest("Cat1");
            var category = new Category { Id = Guid.NewGuid(), Name = "OldName" };
            var otherCategory = new Category { Id = Guid.NewGuid(), Name = "OtherName" };
            SetupCategories(category, otherCategory);
            _mapper.Map<Category>(request).Returns(new Category { Name = request.Name });

            // Act
            var result = await _sut.UpdateAsync(category.Id, request);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, result.Status);
            await _unitOfWork.Received(1).SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_WhenNameIsNotChanged_SavesAndReturnsNoContent()
        {
            // Arrange
            var request = new UpdateCategoryRequest("Cat1");
            var category = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            SetupCategories(category);
            _mapper.Map<Category>(request).Returns(new Category { Name = request.Name });

            // Act
            var result = await _sut.UpdateAsync(category.Id, request);

            // Assert
            Assert.Equal(HttpStatusCode.NoContent, result.Status);
            await _unitOfWork.Received(1).SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_WhenAnotherCategoryHasSameName_ReturnsConflict()
        {
            // Arrange
            var request = new UpdateCategoryRequest("Cat1");
            var category = new Category { Id = Guid.NewGuid(), Name = "OldName" };
            var otherCategory = new Category { Id = Guid.NewGuid(), Name = request.Name };
            SetupCategories(category, otherCategory);
            _mapper.Map<Category>(request).Returns(new Category { Name = request.Name });

            // Act
            var result = await _sut.UpdateAsync(category.Id, request);

            // Assert
            Assert.Equal(HttpStatusCode.Conflict, result.Status);
            await _unitOfWork.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var request = new UpdateCategoryRequest("Cat1");
            SetupCategories();
            _mapper.Map<Category>(request).Returns(new Category { Name = request.Name });

            // Act
            var result = await _sut.UpdateAsync(Guid.NewGuid(), request);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, result.Status);
            await _unitOfWork.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task UpdateAsync_WhenCategoryExists_RemovesCategoryListFromCache()
        {
            // Arrange
            var request = new UpdateCategoryRequest("Cat1");
            var category = new Category { Id = Guid.NewGuid(), Name = "OldName" };
            SetupCategories(category);
            _mapper.Map<Category>(request).Returns(new Category { Name = request.Name });

            // Act
            await _sut.UpdateAsync(category.Id, request);

            // Assert
            await _cacheService.Received(1).RemoveAsync("CategoryListCacheKey", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task CreateAsync_WhenCategoryIsCreated_RemovesCategoryListFromCache()
        {
            // Arrange
            var request = new CreateCategoryRequest("Cat1");
            var category = new Category { Id = Guid.NewGuid(), Name = request.Name };
            SetupCategoryExists(false);
            _mapper.Map<Category>(request).Returns(category);

            // Act
            await _sut.CreateAsync(request);

            // Assert
            await _cacheService.Received(1).RemoveAsync("CategoryListCacheKey", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryExists_RemovesCategoryListFromCache()
        {
            // Arrange
            var category = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            _repository.GetByIdAsync(category.Id).Returns(category);

            // Act
            await _sut.DeleteAsync(category.Id);

            // Assert
            await _cacheService.Received(1).RemoveAsync("CategoryListCacheKey", Arg.Any<CancellationToken>());
        }

        [Fact]
        public async Task DeleteAsync_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var category = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            _repository.GetByIdAsync(category.Id).Returns((Category?)null);

            // Act
            var result = await _sut.DeleteAsync(category.Id);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, result.Status);
            await _unitOfWork.DidNotReceive().SaveChangesAsync();
        }

        [Fact]
        public async Task GetByIdAsync_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var category = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            _repository.GetByIdAsync(category.Id).Returns((Category?)null);

            // Act
            var result = await _sut.GetByIdAsync(category.Id);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, result.Status);
        }

        [Fact]
        public async Task GetCategoryWithProductsAsync_WhenCategoryDoesNotExist_ReturnsNotFound()
        {
            // Arrange
            var category = new Category { Id = Guid.NewGuid(), Name = "Cat1" };
            _repository.GetCategoryWithProductsAsync(category.Id).Returns((Category?)null);

            // Act
            var result = await _sut.GetCategoryWithProductsAsync(category.Id);

            // Assert
            Assert.Equal(HttpStatusCode.NotFound, result.Status);
        }

        [Fact]
        public async Task GetAllListAsync_WhenCacheReadReturnsNull_ReadsFromRepository()
        {
            // Arrange
            var dtos = new List<CategoryDto>();
            _cacheService.GetAsync<List<CategoryDto>>("CategoryListCacheKey", Arg.Any<CancellationToken>())
                .Returns((List<CategoryDto>?)null);
            _mapper.Map<List<CategoryDto>>(Arg.Any<object>()).Returns(dtos);

            // Act
            var result = await _sut.GetAllListAsync(CancellationToken.None);

            // Assert
            Assert.Same(dtos, result.Data);
        }

        [Fact]
        public async Task GetAllListAsync_WhenCacheHasList_PassesTokenToCacheRead()
        {
            // Arrange 
            _cacheService.GetAsync<List<CategoryDto>>("CategoryListCacheKey", Arg.Any<CancellationToken>())
         .Returns(new List<CategoryDto>());
            using var cts = new CancellationTokenSource();

            // Act
            var result = await _sut.GetAllListAsync(cts.Token);

            // Assert
            Assert.Equal(HttpStatusCode.OK, result.Status);
            await _cacheService.Received(1).GetAsync<List<CategoryDto>>("CategoryListCacheKey", cts.Token);
        }

        [Fact]
        public async Task GetAllListAsync_WhenCacheHasNoList_PassesTokenToRepositoryAndCacheWrite()
        {
            // Arrange 
            _cacheService.GetAsync<List<CategoryDto>>("CategoryListCacheKey", Arg.Any<CancellationToken>())
         .Returns((List<CategoryDto>?)null);
            using var cts = new CancellationTokenSource();

            // Act
            var result = await _sut.GetAllListAsync(cts.Token);

            // Assert
            Assert.Equal(HttpStatusCode.OK, result.Status);
            await _repository.Received(1).GetAllAsync(cts.Token);
            await _cacheService.Received(1).AddAsync("CategoryListCacheKey", Arg.Any<List<CategoryDto>>(), cts.Token, Arg.Any<TimeSpan>());
        }

        [Fact]
        public async Task GetAllListAsync_WhenCacheHasList_ReturnsCachedListWithoutReadingRepository()
        {
            // Arrange
            var cached = new List<CategoryDto> {
            new (Guid.NewGuid(), "Category1"),
            new (Guid.NewGuid(), "Category2"),
            new (Guid.NewGuid(), "Category3"),
            new (Guid.NewGuid(), "Category4"),
            new (Guid.NewGuid(), "Category5"),
            };

            var dtos = new List<CategoryDto>();
            _cacheService.GetAsync<List<CategoryDto>>("CategoryListCacheKey", Arg.Any<CancellationToken>())
                .Returns(cached);
            _mapper.Map<List<CategoryDto>>(Arg.Any<object>()).Returns(dtos);

            // Act
            var result = await _sut.GetAllListAsync(CancellationToken.None);

            // Assert
            Assert.Same(cached, result.Data);
            await _repository.DidNotReceive().GetAllAsync(Arg.Any<CancellationToken>());
        }
    }
}
