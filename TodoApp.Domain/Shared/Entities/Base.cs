namespace TodoApp.Domain.Shared.Entities
{
    public class Base : IEntity<Guid>
    {
        public Guid Id { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
