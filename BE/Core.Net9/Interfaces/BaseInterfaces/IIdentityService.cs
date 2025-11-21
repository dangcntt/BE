using Core.Net9.Helpers;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Helpers;

namespace Core.Net9.Interfaces.BaseInterfaces
{
    public interface IIdentityService
    {
        Task<User> Authenticate(AuthRequest model);

        Task<bool> CheckUser(string username);

        Task<AuthResponse> RegisterAsync(User model);

        Task<dynamic> LoginAsync(AuthRequest model);

        Task<AuthResponse> TokenAsync(AuthRequest model);

         Task<AuthResponse> RefreshTokenAsync(AuthRequest model);

        Task<AuthResponsePaygov> GetTokenPaygov(AuthRequest model);

        Task<AuthResponsePaygov> GetTokenOthers(AuthRequest model);
   
    }
}