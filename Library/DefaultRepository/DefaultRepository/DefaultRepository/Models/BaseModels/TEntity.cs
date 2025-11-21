namespace DefaultRepository.Models.BaseModels
{
    public interface TEntity<T>
    {
        T Id { get; set; }
    }
}