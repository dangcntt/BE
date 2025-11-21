using System.Collections.Generic;
using System.Threading.Tasks;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;

namespace DefaultRepository.Interfaces
{
    public interface IAsyncRepository<TEntity, UEntityId> where TEntity : IIdEntity<UEntityId>
    {
        Task<long> CountAsync();
        Task<TEntity> GetByIdAsync(UEntityId id);
        Task<TEntity> CreateAsync(TEntity entity);
        Task<TEntity> UpdateAsync(TEntity model);
        Task DeleteAsync(TEntity model);
        Task<List<TEntity>> GetAsync();
        
        
        Task<PagingModel<TEntity>> GetPagingAsync(PagingParam param);
    }
}