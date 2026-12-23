namespace CAT.Domain.Entities.Shared
{
    public interface IAuditEntity
    {
        public DateTime CreatedDate { get; set; }

        public DateTime? UpdatedDate { get; set; }
    }
}
