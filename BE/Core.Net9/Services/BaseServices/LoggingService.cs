using System;
using System.Threading.Tasks;
using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Extensions;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.Params.BaseParam;
using Microsoft.AspNetCore.Http;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Core.Net9.Services.BaseServices
{
    public class LoggingService : BaseService, ILoggingService
    {
        private readonly IMongoCollection<Logging> _loggingCollection;
        private BaseMongoDang<Logging, string> BaseMongoDang;
        private Logging _logging = new Logging(); 

        public LoggingService(DataContext context, IHttpContextAccessor httpContext) : base(context, httpContext)
        {
            _loggingCollection = context.Loggings;
            BaseMongoDang = new BaseMongoDang<Logging, string>(context.Loggings);
        }

        public async Task<bool> SaveChanges(bool clear = false)
        {
            if (CurrentUser != default)
            {
                _logging.FullName = CurrentUser.FullName;
                _logging.DonViId = CurrentUser.DonVi.Id;
                _logging.DonViName = CurrentUser.DonVi.Ten;
                _logging.CreatedAt = DateTime.Now;
                _logging.CreatedBy = CurrentUserName;
            }
            else
            {
                _logging.FullName = "SYNC";
                _logging.CreatedAt = DateTime.Now;
                _logging.CreatedBy = CurrentUserName;
            }

            _logging.Id = BsonObjectId.GenerateNewId().ToString();
            
            var result = await BaseMongoDang.CreateAsync(_logging);
            
            return true;
        }

        public LoggingService WithCollectionName(string collectionName)
        {
            _logging.CollectionName = collectionName;
            return this;
        }

        public LoggingService WithContent(string content)
        {
            _logging.ContentLog = content;
            return this;
        }

        public LoggingService WithAction(string action)
        {
             _logging.Action = action;
             return this;
        }

        public LoggingService WithActionResult(string actionResult)
        {
             _logging.ActionResult = actionResult;
             return this;
        }

        public LoggingService WithNameActionResult(string nameAction)
        {
            _logging.NameActionResult = nameAction;
            return this;
        }

        public LoggingService WithBsonElementId(string bsonElementId)
        {
            _logging.BsonElementId = bsonElementId;
            return this;
        }

        public LoggingService WithBsonElementValue(string bsonElementValue)
        {
             _logging.BsonElementValue = bsonElementValue;
             return this;
        }

        public async Task<Logging> GetById(string id)
        {
            return await _loggingCollection.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefaultAsync();
        }

        public Task<Logging> Create(string content)
        {
            throw new NotImplementedException();
        }

        public async Task<dynamic> GetPaging(LoggingPaging param)
        {
            PagingModel<Logging> result = new PagingModel<Logging>();
            var builder = Builders<Logging>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => x.IsDeleted == false));
            if (!String.IsNullOrEmpty(param.Content))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.ContentLog.Trim().ToLower().Contains(param.Content.Trim().ToLower())));
            }
            if (!String.IsNullOrEmpty(param.DonViId))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.DonViId == param.DonViId));
            }
            if (!String.IsNullOrEmpty(param.FullName))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.FullName == param.FullName));
            }
            if (!String.IsNullOrEmpty(param.UserName))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.CreatedBy == param.UserName));
            }
            string sortBy = nameof(User.CreatedAt);
            result.TotalRows = await _loggingCollection.CountDocumentsAsync(filter);
            result.Data = await _loggingCollection.Find(filter)
                .Sort(param.SortDesc
                    ?Builders<Logging>
                        .Sort.Ascending(x=>x.CreatedAt)
                    :Builders<Logging>
                        .Sort.Descending(x => x.CreatedAt))
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            return result;
        }
    }
}