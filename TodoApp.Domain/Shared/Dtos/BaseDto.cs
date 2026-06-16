namespace TodoApp.Domain.Shared.Dtos
{
    public class BaseDto
    {
        public Guid Id { get; set; } = default!;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
