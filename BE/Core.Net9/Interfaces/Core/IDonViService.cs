using DefaultRepository.NghiepVu;
using DefaultRepository.Params;
using DefaultRepository.Params.BaseParam;

namespace Core.Net9.Interfaces.Core
{
    public interface IDonViService
    {
        Task<dynamic> Create(DonVi model);

        Task<dynamic> Update(DonVi model);

        Task Delete(string id);

        Task<dynamic> GetById(string id);

        Task<dynamic> GetTree();

        Task<dynamic> GetTreeAll();

        Task<dynamic> GetAll();

        Task<dynamic> GetListDVById (DonViParam param);

        Task<dynamic> GetListDVSuDung (string id);

        List<string> GetListDonViId(string donViId);

        Task<dynamic> GetCodeDVCha ();

        Task<dynamic> UpdateIsSyncQG();

        Task<dynamic> UpdateMaDonVi();
 
        Task<dynamic> UpdateMaDonViH();

        Task<dynamic> UpdateSortDonVi();

        Task<dynamic> UpdateCapDv();

    }
}