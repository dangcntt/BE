using Core.Net9.Data;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.NghiepVu;
using DefaultRepository.Common;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace Core.Net9.Services.NghiepVuServices
{
    public class CategoryService: BaseAsyncRepository<CommonModel, string>, ICategoryService
    {
        public CategoryService(DataContext context, IHttpContextAccessor contextAccessor ,  ILoggingService loggingService) :
            base(context, contextAccessor , loggingService)
        {
        }   

        public async Task<dynamic>  GetAllCompact()
        {
            var list =await _collection.AsQueryable().Where(x => x.IsDeleted != true && x.Id != null).Select(x => new
                {x.Id , x.Name , x.Code,x.QGCode }).ToListAsync();
            return list;
        }

        public void GetNameCollection(string nameCollection)
        {
            _collection  = _context.GetCategoryCollectionAs(nameCollection);  
        }
    }
}
