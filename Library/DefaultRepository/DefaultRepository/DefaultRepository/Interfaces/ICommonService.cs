using System.Collections.Generic;
using System.Threading.Tasks;
using DefaultRepository.Common;
using DefaultRepository.Models.BaseModels;

namespace DefaultRepository.Interfaces
{
    public interface ICommonService : IAsyncRepository<CommonModel, string>
    {
        void GetNameCollection(string nameCollection);

        Task<List<Model>> GetAll();
        
        
        Task<List<Model>> GetAllTimKiem();
        
        Task<dynamic> GetByCode(string code);
    }


}