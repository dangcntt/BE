using Core.Net9.Constant;
using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.Models.BaseModels;
using Core.Net9.Services.BaseServices;
using Core.Net9.ViewModels;
using DefaultRepository.Common;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;

using DefaultRepository.NghiepVu;
using DefaultRepository.Params;
using DefaultRepository.Params.BaseParam;
using MongoDB.Bson;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Exceptions.EResultResponse;


namespace Core.Net9.Services.Core
{
    public class DonViService : BaseService, IDonViService
    {
        private DataContext _context;
        private BaseMongoDang<DonVi, string> BaseMongoDang;
   
        private IMongoCollection<DonVi> _collection;
        private IMongoCollection<User> _collectionUser;
        public DonViService(ILoggingService logger, DataContext context,
            IHttpContextAccessor contextAccessor)
            : base(context, contextAccessor)
        {
            _context = context;
            BaseMongoDang = new BaseMongoDang<DonVi, string>(_context.DonVis);
       
            _collection = context.DonVis;
            _collectionUser = _context.Users;
        }

        public async Task<dynamic> Create(DonVi model)
        {
            if (model == default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var donVi = _collection.Find(x => x.MaCoQuan == model.MaCoQuan && !x.IsDeleted ).FirstOrDefault();
            if (donVi != default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.NOT_EXIST.ToString())
                    .WithMessage("Đã tồn tại mã định danh trong hệ thống");

            var entity = new DonVi()
            {
                Id = BsonObjectId.GenerateNewId().ToString(),
                Ten = model.Ten,
                MaCoQuan = model.MaCoQuan,
                CapDV = model.CapDV,
                DonViCha = model.DonViCha,
                OldId = model.OldId,
            };
            var result = await BaseMongoDang.CreateAsync(entity);
            if (model.DonViCha != null)
            {
                var builder = Builders<User>.Filter;
                var filter = builder.Empty;
                filter = builder.And(filter, builder.Where(x => x.DonViIds != default && x.DonViIds.Any(s => s == model.DonViCha)));
                var update = Builders<User>.Update.Push(y => y.DonViIds, entity.Id);
                var resultUser = _collectionUser.UpdateManyAsync(filter, update);
                if (resultUser== default)
                    throw new ResponseMessageException()
                        .WithCode(EResultResponse.FAIL.ToString())
                        .WithMessage(DefaultMessage.CREATE_FAILURE);
            }
            if (result.Entity.Id == default || !result.Success)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.CREATE_FAILURE);

            return entity;
        }

        public async Task<dynamic> Update(DonVi model)
        {
            if (model == default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Dữ liệu không được trống.");

            var donVi = _collection.Find(x => x.Id != model.Id && x.MaCoQuan == model.MaCoQuan && !x.IsDeleted).FirstOrDefault();
            if (donVi != default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.NOT_EXIST.ToString())
                    .WithMessage("Đã tồn tại mã định danh trong hệ thống");

            var entity = _collection.Find(x => x.Id == model.Id && !x.IsDeleted).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.NOT_EXIST.ToString())
                    .WithMessage("Không tìm thấy dữ liệu");

            var tenDonViOld = entity.Ten;
            entity.Ten = model.Ten;
            entity.MaCoQuan = model.MaCoQuan;
            entity.CapDV = model.CapDV;
            entity.DonViCha = model.DonViCha;
            entity.OldId = model.OldId;
            var result = await BaseMongoDang.UpdateAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.UPDATE_FAILURE);

            //await UpdateDonViName(entity.Id, entity.Ten);
            return entity;
        }

        //public async Task UpdateDonViName(string id, string name)
        //{
        //    var builder = Builders<CanBoCongChucModel>.Filter;
        //    var filter = builder.Empty;
        //    filter = builder.And(filter, builder.Where(x => !x.IsDeleted));
        //    //======================================================================================
        //    var filterDonVi = builder.And(filter,
        //          builder.Where(x => x.DonVi != default && x.DonVi.Id == id));
        //    var updateDonVi = Builders<CanBoCongChucModel>.Update
        //        .Set(x => x.DonVi.Ten, name);

        //    //======================================================================================
        //    var filterDonViQuanLy = builder.And(filter,
        //          builder.Where(x => x.DonViQuanLy != default && x.DonViQuanLy.Id == id));
        //    var updateDonViQuanLy = Builders<CanBoCongChucModel>.Update
        //        .Set(x => x.DonViQuanLy.Ten, name);

        //    //======================================================================================
        //    var filterDonViSuDung = builder.And(filter,
        //          builder.Where(x => x.DonViSuDung != default && x.DonViSuDung.Id == id));
        //    var updateDonViSuDung = Builders<CanBoCongChucModel>.Update
        //        .Set(x => x.DonViSuDung.Ten, name);
        //}

        public async Task Delete(string id)
        {
            if (id == default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_EMPTY);

            var entity = _collection.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefault();
            if (entity == default)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DATA_NOT_FOUND);

            entity.IsDeleted = true;
            var result = await BaseMongoDang.DeleteAsync(entity);
            if (!result.Success)
                throw new ResponseMessageException()
                    .WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage(DefaultMessage.DELETE_FAILURE);
        }
        
        public async Task<dynamic> GetById(string id)
        {
            var model = await _collection.Find(x => x.Id == id && x.IsDeleted != true).FirstOrDefaultAsync();
            return model; 
        }

        public async Task<dynamic> GetAll()
        {
            var builder = Builders<DonVi>.Filter;
            var filter = builder.Empty;
            filter = builder.And(filter, builder.Where(x => !x.IsDeleted ));
            var listBson = await _context.DonVis.Find(filter).Project<DonViTest>(Projection.projectionDonVi).ToListAsync(); 
            return listBson; 
        }

        public async Task<dynamic> GetListDVById(DonViParam param)
        {
            PagingModel<DonVi> result = new PagingModel<DonVi>();
            var builder = Builders<DonVi>.Filter;
            var filter = builder.Empty;

            filter = builder.And(filter, builder.Where(x => x.IsDeleted == false));
            if (!String.IsNullOrEmpty(param.Content))
                filter = builder.And(filter, builder.Where(x => x.Ten.Trim().ToLower().Contains(param.Content.Trim().ToLower())));

            if (!String.IsNullOrEmpty(param.idDonVi))
            {
                filter = builder.And(filter, builder.Where(x => x.DonViCha == param.idDonVi));
            }
            else
            {
                filter = builder.And(filter, builder.Where(x => x.DonViCha == null));
            }
            string sortBy = nameof(CommonModel.Sort);
            result.TotalRows = await _collection.CountDocumentsAsync(filter);
            result.Data = await _collection.Find(filter)
                .Sort(param.SortDesc
                    ? Builders<DonVi>
                        .Sort.Descending(sortBy)
                    : Builders<DonVi>
                        .Sort.Ascending(sortBy))
                .Skip(param.Skip)
                .Limit(param.Limit)
                .ToListAsync();
            return result;
        }

        public async Task<dynamic> GetListDVSuDung(string id)
        {
            var listDonVi = await _context.DonVis.Find(x  => x.IsDeleted ==false && x.Id == id).ToListAsync();
            var parents = listDonVi.Where(x => x.Id == id).ToList();
            List<DonViTreeVM> list = new List<DonViTreeVM>();
            foreach (var item in parents)
            {
                DonViTreeVM donVi = new DonViTreeVM(item);
                list.Add(donVi);
                GetLoopItemDonViSuDung(ref list, donVi);
            }
            return list;
        }

        public async Task<dynamic> GetTree()
        {
            if (CurrentUser == null)
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Lỗi vui lòng đăng nhập lại để lấy dữ liệu.");

            if (CurrentUser == default || CurrentUser.UnitTreeRange == null)
                return null;

            List<DonViTreeVM> list = new List<DonViTreeVM>();
            List<DonViShort> listUnitTreeRange = new List<DonViShort>();
            if (CurrentUser.UnitTreeRange == default || CurrentUser.UnitTreeRange.Count == 0)
            {
                listUnitTreeRange.Add(CurrentUser.DonVi);
            }
            else
            {
                listUnitTreeRange.AddRange(CurrentUser.UnitTreeRange);
            }
            foreach (var donViShort in listUnitTreeRange)
            {
                var listDonVi = await _context.DonVis.Find(x  => x.IsDeleted ==false).ToListAsync();
                var parents = listDonVi.Where(x => x.Id == donViShort.Id).ToList();
                var listId = new List<String>();
                foreach (var item in parents)
                {
                    DonViTreeVM donVi = new DonViTreeVM(item);
                    list.Add(donVi);
                    listId.Add(donVi.Id);
                    GetLoopItem(ref list,listDonVi, donVi);
                }
            }
            return list;
        }

        public async Task<dynamic> GetTreeAll()
        {
            List<DonViTreeVM> list = new List<DonViTreeVM>();
         
                var listDonVi = await _context.DonVis.Find(x  => x.IsDeleted ==false).SortBy(x=>x.Ten).ToListAsync();
                var parents = listDonVi.Where(x => x.DonViCha == null).ToList();
                var listId = new List<String>();
                foreach (var item in parents)
                {
                    DonViTreeVM donVi = new DonViTreeVM(item);
                    list.Add(donVi);
                    GetLoopItem(ref list,listDonVi, donVi);
                }
                return list;
        }

        private List<DonViTreeVM> GetLoopItem(ref List<DonViTreeVM> list, List<DonVi> items, DonViTreeVM target)
        {
            try
            {
                var coquan = items.FindAll((item) => item.DonViCha == target.Id).OrderBy(x=>x.Ten).ToList();
                if (coquan.Count > 0)
                {
                    target.Children = new List<DonViTreeVM>();
                    foreach (var item in coquan)
                    {
                        DonViTreeVM itemDV = new DonViTreeVM(item);
                        target.Children.Add(itemDV);
                        GetLoopItem(ref list, items, itemDV);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
            }
            return null;
        }

        private Task<List<DonViTreeVM>> GetLoopItemDonViSuDung(ref List<DonViTreeVM> list, DonViTreeVM target)
        {
            try
            {
                var coquan =  _context.DonVis.Find(x => x.DonViCha == target.Id && x.IsDeleted == false).ToList();
                if (coquan.Count > 0)
                {
                    target.Children = new List<DonViTreeVM>();
                    foreach (var item in coquan)
                    {
                        DonViTreeVM itemDV = new DonViTreeVM(item);
                        target.Children.Add(itemDV);
                        GetLoopItemDonViSuDung(ref list, itemDV);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
            }

            return null;
        }

        public List<string> GetListDonViId(string coQuanId)
        {
            var listDonVi = _context.DonVis.AsQueryable().Where(x=>x.IsDeleted == false).ToList();
            var parents = listDonVi.Where(x => x.Id == coQuanId).ToList();
            List<string> list = new List<string>();
            foreach (var item in parents)
            {
                list.Add(item.Id);
                GetLoopItemCoQuan(ref list, listDonVi, item.Id);
            }
            return list;
        }

        public async Task<dynamic> GetCodeDVCha()
        {
            var listDonVi = await _context.DonVis.Find(x => x.IsDeleted == false && x.DonViCha != null && x.MaCoQuanCha == null).ToListAsync();
            foreach (var item in listDonVi)
            {
                var donVi = _context.DonVis.Find(x => x.Id == item.DonViCha).FirstOrDefault();
                item.MaCoQuanCha = donVi.MaCoQuan;
                var result = await BaseMongoDang.UpdateAsync(item);
            }
            return null;
        }

        public async Task<dynamic> UpdateIsSyncQG()
        {
            var listDonVi = await _context.DonVis.Find(x => x.IsDeleted == false).ToListAsync();
            foreach (var item in listDonVi)
            {
                var donVi = _context.DonVis.Find(x => x.Id == item.Id).FirstOrDefault();
                item.IsSyncQG = true;
                var result = await BaseMongoDang.UpdateAsync(item);
            }
            return null;
        }

        public async Task<dynamic> UpdateMaDonVi()
        {
            var listH = await _context.DonVis.Find(x => x.DonViCha == "64413eb3821e5ff76ae0cb58" && !x.IsDeleted && x.MaCoQuan == "H"  && x.Id != "64413eb3821e5ff76ae0cb58").SortBy(x=>x.Ten).ToListAsync();
            int i = 50; 
            foreach (var item in listH)
            {
                var entity = _collection.Find(x => x.Id == item.Id).FirstOrDefault();
                entity.MaCoQuan = "H20." + i ;
                var check = _collection.Find(x => x.MaCoQuan == entity.MaCoQuan).FirstOrDefault();
                if (check == null)
                {
                    var result = await BaseMongoDang.UpdateAsync(entity);
                    var listCon = await _collection.Find(x => !x.IsDeleted && x.DonViCha == item.Id).ToListAsync();
                    int y = 1;
                    foreach (var VARIABLE in listCon)
                    {
                        var entityCon = _collection.Find(x => x.Id == VARIABLE.Id).FirstOrDefault();
                        entityCon.MaCoQuan = entity.MaCoQuan + "." + y ;
                        var checkCon = _collection.Find(x => !x.IsDeleted && x.MaCoQuan == entityCon.MaCoQuan).FirstOrDefault();
                        if (checkCon == null)
                        {
                            var resultCon = await BaseMongoDang.UpdateAsync(entityCon);
                        }
                        y++; 
                    }
                }
                i++;
            }
            return null;
        }

        public async Task<dynamic> UpdateMaDonViH()
        {
            var listH = await _context.DonVis.Find(x =>  !x.IsDeleted && x.MaCoQuan == "H"  && x.Id != "64413eb3821e5ff76ae0cb58").SortBy(x=>x.CapDV).ToListAsync();
            foreach (var item in listH)
            {
                var donViCha = _collection.Find(x => x.Id == item.DonViCha).FirstOrDefault();
                if (donViCha != null)
                {
                    continue;
                }
            }
            return null;
        }
        
        public async Task<dynamic> UpdateSortDonVi()
        {
            var listH = await _context.DonVis.Find(x =>  !x.IsDeleted && x.CapDV == 4).SortBy(x=>x.CreatedAt).ToListAsync();
            foreach (var item in listH)
            {
                if (item.MaCoQuan.Contains("."))
                {
                    var str = item.MaCoQuan.Split(".");
                    item.Sort = Int32.Parse(str[str.Length - 1]) ;
                }
                var filter = Builders<DonVi>.Filter.Where(x => x.Id ==  item.Id);
                var update = Builders<DonVi>.Update.Set(x => x.Sort, item.Sort);
                var result = _collection.UpdateOneAsync(filter, update);
            }
            return null;
        }

        public async Task<dynamic> UpdateCapDv()
        {
            var listH = await _context.DonVis.Find(x =>  !x.IsDeleted).SortBy(x=>x.CreatedAt).ToListAsync();
            foreach (var item in listH)
            {
                if (item.MaCoQuan.Contains("."))
                {
                    var str = item.MaCoQuan.Split(".");
                    item.CapDV =str.Length  ;
                }
                var filter = Builders<DonVi>.Filter.Where(x => x.Id ==  item.Id);
                var update = Builders<DonVi>.Update.Set(x => x.CapDV, item.CapDV);
                var result = _collection.UpdateOneAsync(filter, update);
            }
            return null;
        }
      

        private List<string> GetLoopItemCoQuan(ref List<string> list, List<DonVi> items, string target)
        {
            try
            {
                var coquan = items.FindAll((item) => item.DonViCha == target).ToList();
                if (coquan.Count > 0)
                {
                    foreach (var item in coquan)
                    {
                        list.Add(item.Id);
                        GetLoopItemCoQuan(ref list, items, item.Id);
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                var message = ex.Message;
            }
            return null;
        }
    }
}