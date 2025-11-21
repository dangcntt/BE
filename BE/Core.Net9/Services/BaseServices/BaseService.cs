using Core.Net9.Data;
using Core.Net9.Models.BaseModels;
using MongoDB.Driver;

namespace Core.Net9.Services.BaseServices
{
    public abstract class BaseService
    {
        private readonly IHttpContextAccessor _contextAccessor;
        private readonly DataContext _context;
        //protected readonly ApplicationDbContext context;
        private HttpContext _httpContext { get { return _contextAccessor.HttpContext; } }
        private User _appUser;
        protected User CurrentUser => GetCurrentUser();
        protected string CurrentUserName => GetCurrentUser()?.UserName;
        protected string IdUserName=> GetCurrentUser()?.Id;
        protected string IdDonVi=> GetCurrentUser()?.DonVi.Id;

        public BaseService()
        {
        }
        public BaseService(DataContext context,
            IHttpContextAccessor contextAccessor)
        {
            _context = context;
            _contextAccessor = contextAccessor;
        }

        private User GetCurrentUser()
        {
            // if (!_httpContext.User.Identity.IsAuthenticated)
            //     return new User();

            if (_appUser != null)
                return _appUser;

            var userId = _httpContext.User?.Claims.FirstOrDefault(x => x.Type == "id")?.Value;
            if(userId != default)
                _appUser = _context.Users.FindAsync(x => x.Id == userId).Result.FirstOrDefault();
            return _appUser;
        }
    }
}