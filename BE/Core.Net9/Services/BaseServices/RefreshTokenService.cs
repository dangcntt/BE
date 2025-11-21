using Core.Net9.Data;
using Core.Net9.Interfaces;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using MongoDB.Driver;

namespace Core.Net9.Services.BaseServices
{
    public class RefreshTokenService : BaseService, IRefreshTokenService
    {
        private DataContext _context;
        private BaseMongoDang<RefreshToken, string> BaseMongoDang;
        private ILoggingService _logger;
        IMongoCollection<RefreshToken> _collection;
        
        public RefreshTokenService(
            ILoggingService logger,
            DataContext context,
            IHttpContextAccessor contextAccessor) :
            base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<RefreshToken, string>(_context.RefreshToken);
            _collection = context.RefreshToken;
        }

        public async Task<RefreshToken> Create(RefreshToken model)
        {
            if (model == default)
            {
                throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var result = await BaseMongoDang.CreateAsync(model);
            // if (result.Entity.Id == default || !result.Success)
            // {
            //     throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
            //         .WithMessage(DefaultMessage.CREATE_FAILURE);
            // }
            return model;
        }

        public async Task<RefreshToken> Update(RefreshToken model)
        {
            if (model == default)
            {
                throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var result = await BaseMongoDang.UpdateAsync(model);
            if (result.Entity.Id == default || !result.Success)
            {
                throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            return model;
        }

        public async Task Delete(string id)
        {
            if (id == default)
            {
                throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var result = await BaseMongoDang.DeleteByIdAsync(id);
            if (result.Entity.Id == default || !result.Success)
            {
                throw new ResponseMessageException().WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);
            }
        }

        public async Task<IEnumerable<RefreshToken>> GetAllAsync()
        {
            return await _context.RefreshToken.Find(_ => true).ToListAsync();
        }

        public async Task<RefreshToken> GetById(string id)
        {
            return await _context.RefreshToken.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<RefreshToken> GetByUserId(string userId)
        {
            return await _context.RefreshToken.Find(x => x.UserId == userId)
                .SortByDescending(x => x.ExpiryDate)
                .FirstOrDefaultAsync();
        }

        public async Task<RefreshToken> GetByJwtId(string jwtId)
        {
            return await _context.RefreshToken.Find(x => x.JwtId == jwtId).FirstOrDefaultAsync();
        }
    }
}