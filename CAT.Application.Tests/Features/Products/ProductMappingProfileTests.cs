using AutoMapper;
using CAT.Application.Features.Products;
using CAT.Application.Features.Products.CreateUseCase;
using CAT.Application.Features.Products.UpdateUseCase;
using CAT.Domain.Entities;
using Microsoft.Extensions.Logging.Abstractions;

namespace CAT.Application.Tests.Features.Products
{
    public class ProductMappingProfileTests
    {
        private readonly IMapper _mapper = new MapperConfiguration(
    cfg => cfg.AddProfile<ProductMappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

        [Fact]
        public void Map_FromCreateProductRequest_SetsStock()
        {
            var product = _mapper.Map<Product>(new CreateProductRequest("Pen", 10m, 7, Guid.NewGuid()));

            Assert.Equal(7, product.Stock);
        }

        [Fact]
        public void Map_FromUpdateProductRequest_SetsStock()
        {
            var product = _mapper.Map<Product>(new UpdateProductRequest("Pen", 10m, 7, Guid.NewGuid()));

            Assert.Equal(7, product.Stock);
        }

        [Fact]
        public void Map_FromCreateProductRequestWithNegativeStock_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _mapper.Map<Product>(new CreateProductRequest("Pen", 10m, -7, Guid.NewGuid())));
        }

        [Fact]
        public void Map_FromUpdateProductRequestWithNegativeStock_Throws()
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => _mapper.Map<Product>(new UpdateProductRequest("Pen", 10m, -7, Guid.NewGuid())));
        }
    }
}
