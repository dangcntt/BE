using DefaultRepository.NghiepVu;

namespace Core.Net9.Interfaces.Core
{
    public interface IDiaGioiHanhChinhService
    {
        Task<dynamic> Create(DiaGioiHanhChinhModel model);

        Task<dynamic> Update(DiaGioiHanhChinhModel model);

        Task Delete(string id);

        Task<dynamic> GetById(string id);

        Task<dynamic> GetListChildByCode(string code);

        Task<dynamic> GetListByLevel(int level);
    }
}