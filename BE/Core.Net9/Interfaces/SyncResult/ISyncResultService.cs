using Core.Net9.Models.SyncResult;
using DefaultRepository.Params.BaseParam;

namespace Core.Net9.Interfaces.SyncResult
{
    public interface ISyncResultService
    {
        Task<dynamic> Create(SyncResultModel model);

        Task<dynamic> GetPaging(PagingParam param);
    }
}