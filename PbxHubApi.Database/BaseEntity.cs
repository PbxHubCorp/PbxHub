namespace PbxHubApi.Database;

public abstract class BaseEntity<T>
{
    /// <summary>
    /// By convention, a property named Id will be configured as the primary key of an entity.
    /// </summary>
    public T Id { get; set; }
}