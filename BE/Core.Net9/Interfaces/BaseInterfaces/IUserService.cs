using Core.Net9.Models.BaseModels;
using Core.Net9.ViewModels;
using DefaultRepository.FromBodyModels;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.NghiepVu;
using DefaultRepository.Params.BaseParam;
namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IUserService
    {
        Task<dynamic> Create(User model);

        Task<dynamic> CreateSyncLocal(UserSyncLocalShort model);

        Task<MessageModel> CreateByEmailCBCC(User model);
   
        // Task<dynamic> CreateUserByCanBoCongChuc(User model);

        Task<dynamic> Update(User model);

        Task Delete(string id);
        
        Task DeleteByEmail(string email);

        Task<dynamic> Get();

        Task<dynamic> GetById(string id);

        // Task<dynamic> GetByEmail(string email);

        Task<dynamic> GetPaging(UserPaging param);

        Task<dynamic> GetPagingUserIdDeleted(UserPaging param);

        Task<dynamic> ChangePassword(UserVM model);

        Task<dynamic> ChangeDonVi(string id , DonViShort donViShort , PhongBanModelShort phongBanShort);

        Task<dynamic> ResetPassword(IdFromBodyModel id);

        Task<dynamic> ChangeProfile(User model);

        Task<User> FindUserWithUserName(string input);

        Task<dynamic> GetByEmail(string email);

        Task<dynamic> UpdateRole(User model);

        Task<dynamic> LockAccount(IdLockAccountFromBodyModel model);

        Task<bool> ChangeAvatar(string id, string userId);

        Task<dynamic> CreateUserByDonVi(IdFromBodyModel model);

        Task<bool> ResetAvatar(string id);

    }
}