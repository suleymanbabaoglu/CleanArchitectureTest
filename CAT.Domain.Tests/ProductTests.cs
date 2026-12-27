using CAT.Domain.Entities;
using CAT.Domain.Exceptions;

namespace CAT.Domain.Tests
{
    public class ProductTests
    {
        private static Product CreateProduct(int stock)
        {
            var product = new Product { Id = Guid.NewGuid(), Name = "Product1", Price = 100m };
            product.SetStock(stock);
            return product;
        }

        [Fact]
        public void DecreaseStock_WhenStockIsSufficient_ReducesStock()
        {
            // Arrange 
            var product = CreateProduct(10); 

            // Act
            product.DecreaseStock(3);

            // Assert
            Assert.Equal(7, product.Stock);
        }

        [Fact]
        public void DecreaseStock_WhenStockIsInsufficient_ThrowsAndKeepsStock()
        {
            // Arrange 
            var product = CreateProduct(2);

            // Assert
            Assert.Throws<InsufficientStockException>(() => product.DecreaseStock(3));
            Assert.Equal(2, product.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void DecreaseStock_WhenQuantityIsNotPositive_Throws(int quantity)
        {
            // Arrange 
            var product = CreateProduct(2);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => product.DecreaseStock(quantity));
            Assert.Equal(2, product.Stock);
        }

        [Fact]
        public void DecreaseStock_WhenQuantityEqualsStock_SetsStockToZero()
        {
            // Arrange 
            var product = CreateProduct(2); 

            // Act 
            product.DecreaseStock(2);

            // Assert          
            Assert.Equal(0, product.Stock);
        }

        [Fact]
        public void IncreaseStock_WhenQuantityIsPositive_AddsToStock()
        {
            // Arrange 
            var product = CreateProduct(10); 

            // Act
            product.IncreaseStock(3);

            // Assert
            Assert.Equal(13, product.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        public void IncreaseStock_WhenQuantityIsNotPositive_Throws(int quantity)
        {
            // Arrange 
            var product = CreateProduct(2);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => product.IncreaseStock(quantity));
            Assert.Equal(2, product.Stock);
        }

        [Fact]
        public void IncreaseStock_WhenResultOverflows_ThrowsAndKeepsStock()
        {
            // Arrange 
            var product = CreateProduct(int.MaxValue);

            // Assert
            Assert.Throws<OverflowException>(() => product.IncreaseStock(1));
            Assert.Equal(int.MaxValue, product.Stock);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(25)]
        public void SetStock_WhenQuantityIsZeroOrPositive_SetsStock(int quantity)
        {
            // Arrange 
            var product = CreateProduct(2);

            // Act
            product.SetStock(quantity);

            // Assert
            Assert.Equal(quantity, product.Stock);
        }

        [Fact]
        public void SetStock_WhenQuantityIsNegative_ThrowsAndKeepsStock()
        {
            // Arrange 
            var product = CreateProduct(2);

            // Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => product.SetStock(-5));
            Assert.Equal(2, product.Stock);
        }
    }
}
