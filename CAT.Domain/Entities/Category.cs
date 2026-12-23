using CAT.Domain.Entities.Shared;

namespace CAT.Domain.Entities
{
    public class Category : BaseEntity<Guid>, IAuditEntity
    {
        public string Name { get; set; } = default!;
        public List<Product>? Products { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? UpdatedDate { get; set; }
    }
}
