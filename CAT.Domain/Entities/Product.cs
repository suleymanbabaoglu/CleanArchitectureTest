using CAT.Domain.Entities.Shared;
using CAT.Domain.Exceptions;

namespace CAT.Domain.Entities
{
    public class Product : BaseEntity<Guid>, IAuditEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public int Stock { get; private set; }
        public Guid CategoryId { get; set; }
        public Category Category { get; set; } = default!;
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }


        public void DecreaseStock(int quantity)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

            if (Stock < quantity) throw new InsufficientStockException();

            Stock -= quantity;
        }

        public void IncreaseStock(int quantity)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(quantity);

            checked
            {
                Stock += quantity;
            }
        }

        public void SetStock(int quantity)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(quantity);

            Stock = quantity;
        }
    }
}
