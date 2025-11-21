using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.NghiepVu;
using DefaultRepository.Params.BaseParam;
using MongoDB.Bson;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Exceptions.EResultResponse;

namespace Core.Net9.Services.BaseServices
{
    public class UnitRoleService : BaseService, IUnitRoleService
    {
        private DataContext _context;
        private BaseMongoDang<UnitRole, string> BaseMongoDang;
        private IMongoCollection<UnitRole> _collection;
        private IDonViService _donViService;

        public UnitRoleService(ILoggingService logger, DataContext context,
            IHttpContextAccessor contextAccessor,
            IMenuService menuService,
            IDonViService donViService
            )
            : base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<UnitRole, string>(_context.UnitRole);
            _collection = context.UnitRole;
            _donViService = donViService;
        }

        public async Task<dynamic> Create(UnitRole model)
        {
            if (model == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var checkName = _context.UnitRole.Find(x => x.Name == model.Name && x.IsDeleted != true).FirstOrDefault();

            if (checkName != default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.NAME_EXISTED);
            }
            var entity = new UnitRole
            {
                Id = BsonObjectId.GenerateNewId().ToString(),
                Name = model.Name,
                Code = model.Code,
                Description= model.Description,
                Level= model.Level,
                Sort = model.Sort,
                CreatedAt = DateTime.Now,
                CreatedBy =  CurrentUserName,
                IsSpecialUnit = model.IsSpecialUnit,
                IsOnlySeeMe = model.IsOnlySeeMe,
            };
            if (model.IsSpecialUnit && model.DonVis != default && model.DonVis.Count > 0)
            {
                if (entity.DonVis == default)
                    entity.DonVis = new List<DonViShort>();
                if (entity.DonViIds == default)
                    entity.DonViIds = new List<string>();
                foreach (var item in model.DonVis)
                {
                    entity.DonVis.Add(item);
                    entity.DonViIds.AddRange(_donViService.GetListDonViId(item.Id));
                }
            }
            if (model.UnitUsing != default && model.UnitUsing.Count > 0)
            {
                if (entity.UnitUsing == default)
                    entity.UnitUsing = new List<DonViShort>();
                if (entity.UnitUsingIds == default)
                    entity.UnitUsingIds = new List<string>();
                foreach (var item in model.UnitUsing)
                {
                    entity.UnitUsing.Add(item); ;
                    entity.UnitUsingIds.Add(item.Id);
                }
            }
            var result = await BaseMongoDang.CreateAsync(entity);
            if (result.Entity.Id == default || !result.Success)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);
            }
            return entity;
        }

        public async Task<dynamic> Update(UnitRole model)
        {
            if (model == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var entity = _context.UnitRole.Find(x => x.Id == model.Id).FirstOrDefault();
            if (entity == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            }

            var checkName = _context.UnitRole.Find(x => x.Id != model.Id
                                                       && x.Name.ToLower() == model.Name.ToLower()
                                                       && x.IsDeleted != true
            ).FirstOrDefault();
            if (checkName != default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.NAME_EXISTED);
            }
            entity.Name = model.Name;
            entity.Code = model.Code;
            entity.Description = model.Description;
            entity.Sort = model.Sort;
            entity.IsSpecialUnit = model.IsSpecialUnit;
            entity.IsOnlySeeMe = model.IsOnlySeeMe;
            entity.Level = model.Level;
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            if (model.IsSpecialUnit && model.DonVis != default)
            {
                if (entity.DonVis == default)
                    entity.DonVis = new List<DonViShort>();
                if (entity.DonViIds == default)
                    entity.DonViIds = new List<string>();
                entity.DonVis.Clear();
                entity.DonViIds.Clear();
                foreach (var item in model.DonVis)
                {
                    entity.DonVis.Add(item);
                    entity.DonViIds.AddRange(_donViService.GetListDonViId(item.Id));
                }
            }
            else
            {
                entity.DonVis.Clear();
                entity.DonViIds.Clear();
            }
            if (model.UnitUsing != default && model.UnitUsing.Count > 0 )
            {
                if (entity.UnitUsing == default)
                    entity.UnitUsing = new List<DonViShort>();
                if (entity.UnitUsingIds == default)
                    entity.UnitUsingIds = new List<string>();
                entity.UnitUsing.Clear();
                entity.UnitUsingIds.Clear();
                foreach (var item in model.UnitUsing)
                {
                    entity.UnitUsing.Add(item); ;
                    entity.UnitUsingIds.Add(item.Id);
                }
            }
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            await UpdateRolesInUser(entity);
            return entity;
        }

        public async Task Delete(string id)
        {
            if (id == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }


            var entity = _context.UnitRole.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            }
            ;
            entity.IsDeleted = true;
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            var result = await BaseMongoDang.DeleteAsync(entity);
            if (!result.Success)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
            }
        }

        public async Task<dynamic> Get()
        {

            return _context.UnitRole.AsQueryable().Where(x => x.IsDeleted != true).Select(x => 
                new UnitRoleShort(
                    x.Id , x.Name , x.Code,x.IsSpecialUnit, x.IsOnlySeeMe,x.ListSubject,
                    x.DonViIds , x.ListMenu,x.DonVis,  x.UnitUsingIds,x.UnitUsing , x.ListAction,x.Level)).ToList();
        }

        public async Task<dynamic> GetById(string id)
        {
            return await _context.UnitRole.Find(x => x.Id == id && x.IsDeleted != true)
                .FirstOrDefaultAsync();
        }

        public async  Task<dynamic> GetByCurrentUser()
        {
            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");
            var result =  _context.UnitRole.AsQueryable().Where(x => x.IsDeleted != true &&
            ((x.UnitUsing != null  && x.UnitUsingIds.Any(x=> x == CurrentUser.DonVi.Id))
            || x.UnitUsing == null || 
            x.UnitUsing.Count() == 0
            ) && ( CurrentUser.LevelUnitRole !=  null &&
                   ((x.Level == 0 && x.Level >= CurrentUser.LevelUnitRole) 
                                                          || (x.Level > 0 && x.Level > CurrentUser.LevelUnitRole)))
            ).Select(x => 
                new UnitRoleShort(
                    x.Id , x.Name , x.Code,x.IsSpecialUnit, x.IsOnlySeeMe,x.ListSubject,
                    x.DonViIds , x.ListMenu,x.DonVis,  x.UnitUsingIds,x.UnitUsing , x.ListAction , x.Level
                )).ToList();
            if (CurrentUser.IsOnlySeeMe)
            {
                return result.Where(x => x.IsOnlySeeMe == true).ToList();
            }

            return result;
        }

        public async Task<PagingModel<UnitRole>> GetPaging(PagingParam param)
        {
            PagingModel<UnitRole> result = new PagingModel<UnitRole>();
            var builder = Builders<UnitRole>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => x.IsDeleted == false));
            if (!String.IsNullOrEmpty(param.Content))
            {
                filter = builder.And(filter,
                    builder.Where(x => x.Name.Trim().ToLower().Contains(param.Content.Trim().ToLower())));
            }
            string sortBy = nameof(UnitRole.Sort);
            result.TotalRows = await _collection.CountDocumentsAsync(filter);
            result.Data = await _collection.Find(filter)
                .Sort(param.SortDesc
                    ? Builders<UnitRole>
                        .Sort.Descending(sortBy)
                    : Builders<UnitRole>
                        .Sort.Ascending(sortBy))
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            return result;
        }
        
        public async Task<dynamic> UpdateAction(UnitRole model)
        {
            if (model == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);
            }
            var entity = _context.UnitRole.Find(x => x.Id == model.Id).FirstOrDefault();
            if (entity == default)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);
            }
            if (entity.ListAction == default)
                entity.ListAction = new List<string>();
            if (model.ListMenu == default)
                entity.ListMenu = new List<string>();
            if (model.ListMenu == default)
                entity.ListMenu = new List<string>();
            if (model.ListSubject == default)
                entity.ListSubject = new List<Subject>();
            if (model.ListAction != null)
            {
                entity.ListSubject.Clear(); 
                entity.ListMenu.Clear();
                entity.ListAction.Clear();
                foreach (var item in model.ListAction)
                {
                    if(item == null)
                        continue;
                    var action = item.Split("-");
                    if(action[1].Equals(""))
                        continue;
                    var key = entity.ListMenu.Where(x => x == action[1]).FirstOrDefault();
                    if (key == null)
                    {
                        entity.ListMenu.Add(action[1]);
                    }
                    var subject = entity.ListSubject.Where(x => x.subject == action[1] && x.action == action[0]).FirstOrDefault();
                    if (subject == null)
                    {
                        entity.ListSubject.Add(new Subject(){action = action[0], subject = action[1]});
                    }
                    entity.ListAction = model.ListAction;
                }
            }
            entity.ModifiedAt = DateTime.Now;
            entity.ModifiedBy = CurrentUserName;
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
            {
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);
            }
            return entity;
        }

        private async Task UpdateRolesInUser(UnitRole role)
        {
            var filterUser = Builders<User>.Filter.Eq(x => x.UnitRoleId, role.Id);
          //  var a = _context.Users.CountDocumentsAsync(filterUser).Result;
            var update = Builders<User>.Update
                .Set(s => s.UnitRoleId, role.Id)
                .Set(s=>s.UnitRoleCode,role.Code)
                .Set(s=>s.LevelUnitRole, role.Level)
                .Set(s=>s.IsOnlySeeMe,role.IsOnlySeeMe)
                .Set(s => s.DonViIdsByUnitRole, role.DonViIds)
                .Set(s => s.UnitTreeRange, role.DonVis)
                .Set(s => s.ModifiedBy, CurrentUser.UserName)
                .Set(s => s.ModifiedAt, DateTime.Now);
            UpdateResult actionResult
                = await _context.Users.UpdateManyAsync(filterUser, update);
        }
    }
}