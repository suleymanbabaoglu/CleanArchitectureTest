using CAT.Application.Contracts.Persistence;
using CAT.Application.Features.Products.CreateUseCase;
using NSubstitute;

namespace CAT.Application.Tests.Features.Products
{
    public class CreateProductRequestValidatorTests
    {
        private readonly IProductRepository _repository = Substitute.For<IProductRepository>();

        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task Validate_WhenPriceIsNotPositive_HasPriceError(int price)
        {
            var validator = new CreateProductRequestValidator(_repository);
            var request = new CreateProductRequest("Product1", price, 10, Guid.NewGuid());

            var result = await validator.ValidateAsync(request);

            Assert.Contains(result.Errors, e => e.PropertyName == nameof(CreateProductRequest.Price));
        }
    }
}
