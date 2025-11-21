using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.Services.BaseServices;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.NghiepVu;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Core.Net9.Services.Core
{
    public class DiaGioiHanhChinhService : BaseService, IDiaGioiHanhChinhService
    {
        private DataContext _context;
        private BaseMongoDang<DiaGioiHanhChinhModel, string> BaseMongoDang;
        private IMongoCollection<DiaGioiHanhChinhModel> _collection;

        
        public DiaGioiHanhChinhService(ILoggingService logger, DataContext context,
            IHttpContextAccessor contextAccessor)
            : base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<DiaGioiHanhChinhModel, string>(_context.DiaGioiHanhChinh);
            _collection = context.DiaGioiHanhChinh;
        }
        
        public async Task<dynamic> Create(DiaGioiHanhChinhModel model)
        {
            if (model == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = new DiaGioiHanhChinhModel()
            {
                Id = BsonObjectId.GenerateNewId().ToString(),
                Name = model.Name,
                Code = model.Code,
                OldId = model.OldId,
                IdDonViCha = model.IdDonViCha,
            };
            if (model.IdDonViCha != null)
            {
                var donVi = _collection.Find(x => x.Id == model.IdDonViCha).FirstOrDefault();
                entity.Level= donVi.Level + 1; 
            }
            var result = await BaseMongoDang.CreateAsync(entity);
            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);

            return entity;
        }

        public async Task<dynamic> Update(DiaGioiHanhChinhModel model)
        {
            if (model == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage("Dữ liệu không được trống.");

            var entity = _collection.Find(x => x.Id == model.Id).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.NOT_EXIST.ToString())
                    .WithMessage("Không tìm thấy dữ liệu");

            entity.Name = model.Name;
            entity.IdDonViCha = model.IdDonViCha;
            entity.Code = model.Code;
            entity.OldId = model.OldId;
            entity.Sort = model.Sort;
            if (model.IdDonViCha != null)
            {
                var donVi = _collection.Find(x => x.Id == model.IdDonViCha).FirstOrDefault();
                entity.Level= donVi.Level + 1; 
            }

            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);

            return entity;
        }

        public async Task Delete(string id)
        {
            if (id == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = _collection.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            
            entity.IsDeleted = true;
            var result = await BaseMongoDang.DeleteAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException()
                    .WithCode(DefaultRepository.Exceptions.EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
        }

        public async Task<dynamic> GetById(string id)
        {
            var model = await _collection.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefaultAsync();
            return model; 
        }

        public async Task<dynamic> GetListChildByCode(string code)
        {
            var list = _collection.AsQueryable().Where(x => !x.IsDeleted && x.Code != null && x.IdDonViCha == code).
                Select(x=> new {id = x.Id, code = x.Code,name =  x.Name, oldId = x.OldId }).ToList();
            return list;
        }

        public async  Task<dynamic> GetListByLevel(int level)
        {
            var list = _collection.AsQueryable().Where(x => x.IsDeleted != true && x.Id != null && x.Level== level)
                .Select(x=> new {id = x.Id, code = x.Code,name =  x.Name, oldId = x.OldId }).ToList();
            return list;
        }
    }
}