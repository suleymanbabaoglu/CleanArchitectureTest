using CAT.Application.Features.Products.UpdateUseCase;

namespace CAT.Application.Tests.Features.Products
{
    public class UpdateProductRequestValidatorTests
    {
        [Theory]
        [InlineData(0)]
        [InlineData(-5)]
        public async Task Validate_WhenPriceIsNotPositive_HasPriceError(decimal price)
        {
            var validator = new UpdateProductRequestValidator();
            var request = new UpdateProductRequest("Product1", price, 10, Guid.NewGuid());

            var result = await validator.ValidateAsync(request);

            Assert.Contains(result.Errors, e => e.PropertyName == nameof(UpdateProductRequest.Price));
        }
    }
}
