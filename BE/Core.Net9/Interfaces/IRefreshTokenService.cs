using Core.Net9.Models.BaseModels;

namespace Core.Net9.Interfaces
{
    public interface IRefreshTokenService
    {
        Task<RefreshToken> Create(RefreshToken model);

        Task<RefreshToken> Update(RefreshToken model);

        Task Delete(string id);

        Task<IEnumerable<RefreshToken>> GetAllAsync();

        Task<RefreshToken> GetById(string token);

        Task<RefreshToken> GetByUserId(string userId);

        Task<RefreshToken> GetByJwtId(string jwtId);
    }
}