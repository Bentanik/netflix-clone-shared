namespace netflix_clone_shared.Entities;

public interface IBaseEntity
{
    DateTime CreatedAt { get; set; }
    DateTime? ModifiedAt { get; set; }
}
