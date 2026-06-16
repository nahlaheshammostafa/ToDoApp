namespace TodoApp.Domain.Shared.Entities
{
    public interface IEntity
    {
    }
    public interface IEntity<TId> : IEntity
    {
        TId Id { get; set; }
    }
}
