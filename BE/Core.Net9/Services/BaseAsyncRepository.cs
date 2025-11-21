using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Constant;
using DefaultRepository.Exceptions;
using DefaultRepository.Helpers;
using DefaultRepository.Interfaces;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Core.Net9.Services
{
    public class BaseAsyncRepository<TEntity, UEntityId> : IAsyncRepository<TEntity, UEntityId>
        where TEntity : class, IIdEntity<UEntityId>
    {
        private readonly IHttpContextAccessor _contextAccessor;
        protected readonly DataContext _context;
        protected IMongoCollection<TEntity> _collection;
        private readonly ILoggingService _loggingService;
        private HttpContext _httpContext { get { return _contextAccessor.HttpContext; } }
        private User _appUser;
        protected User CurrentUser => GetCurrentUser();
        protected string CurrentUserName => GetCurrentUser()?.UserName;
        public string CollectionName { get; set; }
        private User GetCurrentUser()
        {
            if (_appUser != null)
                return _appUser;

            var userId = _httpContext.User?.Claims.FirstOrDefault(x => x.Type == "id")?.Value;
            if(userId != default)
                _appUser = _context.Users.FindAsync(x => x.Id == userId).Result.FirstOrDefault();

            return _appUser;
        }
        
        public BaseAsyncRepository(DataContext context, IHttpContextAccessor contextAccessor , ILoggingService loggingService)
        {
            _context = context;
            _loggingService = loggingService;
            // _collection = context.Database.GetCollection<TEntity>(nameof(TEntity), null);
            _contextAccessor = contextAccessor;
        }

        public virtual async Task<long> CountAsync()
        {
            return await _collection.Find(x => true).CountDocumentsAsync();
        }

        public virtual async Task<TEntity> GetByIdAsync(UEntityId id)
        {
            return await _collection.Find(x => x.Id.Equals(id)).FirstOrDefaultAsync();
        }

        public virtual async Task<TEntity> CreateAsync(TEntity entity)
        {
            if (entity == default)         
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var model = _collection.Find(x => x.Code == entity.Code).FirstOrDefault();
            if (model != null)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage("Mã Code đã tồn tại trong hệ thống !");
            
            entity.CreatedAt = DateTime.Now;
            entity.ModifiedAt = DateTime.Now;
            entity.CreatedBy = CurrentUser != default ? CurrentUser.UserName : string.Empty;
            entity.ModifiedBy = CurrentUser != default ? CurrentUser.UserName : string.Empty;
            await _collection.InsertOneAsync(entity);
            if (entity.Id == null)
            {
                await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                    .WithAction(EActionLog.CREATED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.CREATE_FAILURE + $"{entity.Name}")
                    .SaveChanges();
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);
            }
            await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                .WithAction(EActionLog.CREATED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.CREATE_SUCCESS + $"{entity.Name}")
                .WithBsonElementId(entity.Id.ToString()).WithBsonElementValue(entity.ToJson()).SaveChanges();

            return entity;
        }

        public virtual async Task<TEntity> UpdateAsync(TEntity model)
        {
            if (model == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = _collection.Find(x => x.Id.Equals(model.Id)).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            /*
            var checkName = _collection.Find(x => x.Id.Equals(model.Id) 
                                                  && x.Name.ToLower() == model.Name.ToLower()
                                                  && x.IsDeleted != true
            ).FirstOrDefault();
            if (checkName != default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.NAME_EXISTED);
            }*/
            model.ModifiedAt = DateTime.Now;
            model.ModifiedBy = CurrentUserName;
            ReplaceOneResult actionResult = await _collection.ReplaceOneAsync(x => x.Id.Equals(model.Id), model, new ReplaceOptions { IsUpsert = true });
            var result = actionResult.IsAcknowledged && actionResult.ModifiedCount > 0;
            if (!result)
            {
                await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                    .WithAction(EActionLog.UPDATED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.UPDATE_FAILURE + $"{entity.Name}")
                    .WithBsonElementId(entity.Id.ToString()).WithBsonElementValue(entity.ToJson()).SaveChanges();
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);  
            }
            await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                .WithAction(EActionLog.UPDATED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.UPDATE_SUCCESS + $"{entity.Name}")
                .WithBsonElementId(entity.Id.ToString()).WithBsonElementValue(entity.ToJson()).SaveChanges();
            return entity;
        }

        public virtual async Task DeleteAsync(TEntity model)
        {
            if (model.Id == null)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = _collection.Find(x => x.Id.Equals(model.Id) && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            entity.IsDeleted = true;
            ReplaceOneResult actionResult
                = await _collection.ReplaceOneAsync(x => x.Id.Equals(entity.Id), entity, new ReplaceOptions { IsUpsert = true });
            var result = actionResult.IsAcknowledged && actionResult.ModifiedCount > 0;
            if (!result)
            {
                await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                    .WithAction(EActionLog.DELETED.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent(DefaultMessage.DELETE_FAILURE+ $"{entity.Name}")
                    .WithBsonElementId(entity.Id.ToString()).WithBsonElementValue(entity.ToJson()).SaveChanges();
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
            }
            await _loggingService.WithCollectionName(_collection.CollectionNamespace.CollectionName)
                .WithAction(EActionLog.DELETED.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent(DefaultMessage.DELETE_SUCCESS + $"{entity.Name}")
                .WithBsonElementId(entity.Id.ToString()).WithBsonElementValue(entity.ToJson()).SaveChanges();
        }

        public virtual async Task<List<TEntity>> GetAsync()
        {
            try
            {
                var list = await _collection.Find(x => !x.IsDeleted  && x.Code != "999999").ToListAsync();
                return list;
            }   
            catch (ResponseMessageException e) {
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(e.ResultString);
            }
            catch (Exception e)
            {
                throw ExceptionError.Exception(e);
            }
        }
        
        
        public virtual async Task<List<TEntity>> GetAsyncTimKiem()
        {
            var list = await _collection.Find(x => !x.IsDeleted).ToListAsync();
            return list;
        }

        public virtual async Task<PagingModel<TEntity>> GetPagingAsync(PagingParam param)
        {
            PagingModel<TEntity> result = new PagingModel<TEntity>();
            var builder = Builders<TEntity>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => x.IsDeleted == false));
            if (!String.IsNullOrEmpty(param.Content))
                filter = builder.And(filter, builder.Where(x => x.Name.Trim().ToLower().Contains(param.Content.Trim().ToLower())
                                       || x.Code.Trim().ToLower().Contains(param.Content.Trim().ToLower())));

            string sortBy = nameof(IIdEntity<string>.CreatedAt);
            result.TotalRows = await _collection.CountDocumentsAsync(filter);
            result.Data = await _collection.Find(filter)
                .Sort(param.SortDesc
                    ? Builders<TEntity>
                        .Sort.Descending(sortBy)
                    : Builders<TEntity>
                        .Sort.Ascending(sortBy))
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            return result;
        }
    }
}