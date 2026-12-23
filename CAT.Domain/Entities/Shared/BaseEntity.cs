namespace CAT.Domain.Entities.Shared
{
    public class BaseEntity<T>
    {
        public T Id { get; set; } = default!;
    }
}
