using DefaultRepository.Common;
using DefaultRepository.Interfaces;

namespace Core.Net9.Interfaces.NghiepVu
{
    public interface ICategoryService : IAsyncRepository<CommonModel, string>
    {
        Task<dynamic> GetAllCompact();
        void GetNameCollection(string nameCollection);
    }
}
