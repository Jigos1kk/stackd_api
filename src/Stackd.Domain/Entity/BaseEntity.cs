namespace Stackd.Domain.Entity
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public Guid Guid { get; protected set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; protected set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; protected set; }
        public void Touch() => UpdatedAt = DateTime.UtcNow;
    }
}
