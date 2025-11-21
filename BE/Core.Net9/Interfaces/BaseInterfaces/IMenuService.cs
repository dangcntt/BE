using Core.Net9.ViewModels;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IMenuService
    {
        Task<dynamic> Create(Menu model);

        Task<dynamic> Update(Menu model);

        Task Delete(string id);

        Task<dynamic> Get();

        Task<dynamic> GetAllVM();

        Task<dynamic> GetById(string id);

        Task<PagingModel<Menu>> GetPaging(PagingParam param);

        Task<List<MenuTreeVM>> GetTree();

        Task<List<MenuTreeVM>> GetTreeList();

        Task<List<MenuTreeVM>> GetTreeAll();

        Task<List<NavMenuVM>> GetTreeListMenuForCurrentUser(List<Menu> listMenu);

        Task<dynamic> UpdateRoleMenu();

        // Task<dynamic> UpdateUnitRole();

        public string ConvertToUnsign(string text); 

    }
}