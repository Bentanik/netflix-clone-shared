namespace netflix_clone_shared.Entities;

public abstract class BaseEntity<T>
{
    public T Id { get; set; } = default!;
    DateTime CreatedAt { get; set; }
    DateTime? ModifiedAt { get; set; }
}
