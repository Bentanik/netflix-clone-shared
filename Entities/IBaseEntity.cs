namespace netflix_clone_shared.Entities;

public abstract class BaseEntity
{
    public DateTime CreatedAt { get; set; }
    public DateTime? ModifiedAt { get; set; }
}

public abstract class BaseEntity<T> : BaseEntity
{
    public T Id { get; set; } = default!;
}
