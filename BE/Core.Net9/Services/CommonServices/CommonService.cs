using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using DefaultRepository.Common;
using DefaultRepository.Interfaces;
using DefaultRepository.Models.BaseModels;
using MongoDB.Driver;

namespace Core.Net9.Services.CommonServices
{
    public class CommonService: BaseAsyncRepository<CommonModel, string>, ICommonService
    {
        public CommonService(DataContext context, IHttpContextAccessor contextAccessor , ILoggingService loggingService) :
            base(context, contextAccessor, loggingService)
        {
        }

        public async Task<List<Model>> GetAll()
        {
            var data = await base.GetAsync();
            if (data == default || data == null)
                return new List<Model>();

            return data.Select(x => new
                Model (x.Id , x.Name , x.Code,x.QGCode)).ToList();
        }

        public async Task<List<Model>> GetAllTimKiem()
        {
            var data = await base.GetAsyncTimKiem();
            if (data == default)
                return new List<Model>();
            return data.Select(x => new Model (x.Id , x.Name , x.Code,x.QGCode)).ToList();
        }

        public async Task<dynamic> GetByCode(string code)
        {
            return _collection.Find(x => x.Code == code && !x.IsDeleted).FirstOrDefault();
        }

        public async Task<dynamic>  GetAllCompact()
        {
            var list = _collection.AsQueryable().Where(x => x.IsDeleted != true && x.Id != null).Select(x => new
                Model (x.Id , x.Name , x.Code,x.Description)).ToList();
            return list;
        }
        public void GetNameCollection(string nameCollection)
        {
            _collection = _context.GetCategoryCollectionAs(nameCollection);
        }
    }
}