using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IUnitRoleService
    {
        Task<dynamic> Create(UnitRole model);

        Task<dynamic> Update(UnitRole model);

        Task Delete(string id);

        Task<dynamic> Get();

        Task<dynamic> GetById(string id);
        
        Task<dynamic> GetByCurrentUser();

        Task<PagingModel<UnitRole>> GetPaging(PagingParam param);

        Task<dynamic> UpdateAction(UnitRole model);

        // Task<dynamic> GetMenuForUser(string userName);
    }
}