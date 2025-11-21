using Core.Net9.Constant;
using Core.Net9.Helpers;
using Core.Net9.Models.BaseModels;
using Core.Net9.Models.Common;
using Core.Net9.Models.SyncResult;
using DefaultRepository.Common;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.NghiepVu;
using MongoDB.Driver;
using File = DefaultRepository.Models.BaseModels.File;

using SyncResultModel = Core.Net9.Models.SyncResult.SyncResultModel;
namespace Core.Net9.Data
{
    public class DataContext
    {
        private IConfiguration _configuration;
        private readonly IMongoClient _mongoClient = null;
        private readonly IMongoDatabase _context = null;
        private readonly IMongoCollection<User> _users;
   
        // private readonly IMongoCollection<Role> _roles;
        private readonly IMongoCollection<Menu> _menu;
        // private readonly IMongoCollection<Module> _module;
        private readonly IMongoCollection<File> _file;
       // private readonly IMongoCollection<FileMinio> _fileMinio;

        private readonly IMongoCollection<Logging> _logging;
        private readonly IMongoCollection<UnitRole> _unitRole;
        private readonly IMongoCollection<RefreshToken> _refreshToken;
        private readonly IMongoCollection<SyncResultModel> _syncResult;
        // Common
        private readonly IMongoCollection<DonVi> _donVi;
        private readonly IMongoCollection<PhongBanModel> _phongBan;
        private readonly IMongoCollection<DiaGioiHanhChinhModel> _diaGioiHanhChinh;

        private readonly IMongoCollection<ErrorModel> _error;

        private readonly Dictionary<string, IMongoCollection<CommonModel>> _listCommonCollection;
        private readonly Dictionary<string, IMongoCollection<ParentModel>> _parentCollection;
        // private readonly IDbSettings _settings;

        // Nghiệp vụ
        public DataContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetValue<string>(ConfigurationDb.CONNECTION_STRING));
            if (client != null)
            {
                _context = client.GetDatabase(configuration.GetValue<string>(ConfigurationDb.DATABASE_NAME));
            }

            _users = _context.GetCollection<User>(DefaultDbContext.USERS);

            _refreshToken = _context.GetCollection<RefreshToken>(DefaultDbContext.REFRESHTOKEN);

            // _roles = _context.GetCollection<Role>("Roles");

            // _module = _context.GetCollection<Module>("Modules");

            _donVi = _context.GetCollection<DonVi>(DefaultDbContext.DONVI);

            _menu = _context.GetCollection<Menu>(DefaultDbContext.MENU);

            _unitRole = _context.GetCollection<UnitRole>(DefaultDbContext.UNITROLE);

            _diaGioiHanhChinh = _context.GetCollection<DiaGioiHanhChinhModel>(DefaultDbContext.DIAGIOIHANHCHINH);

            _file = _context.GetCollection<File>(DefaultDbContext.FILES);

            //_fileMinio = _context.GetCollection<FileMinio>(DefaultDbContext.FILES);

            _logging = _context.GetCollection<Logging>(DefaultDbContext.LOGGING);

            _error = _context.GetCollection<ErrorModel>(DefaultDbContext.ERROR);

            _syncResult = _context.GetCollection<SyncResultModel>(DefaultDbContext.SYNC_RESULT);

            _listCommonCollection = new Dictionary<string, IMongoCollection<CommonModel>>();

            foreach ( string i in ListCommon.listCommon)
            {
                IMongoCollection<CommonModel> colection = _context.GetCollection<CommonModel>(i);
                _listCommonCollection.Add(i, colection);
            }
            _parentCollection = new Dictionary<string, IMongoCollection<ParentModel>>();

            foreach ( string i in ParentCommon.parentCommon)
            {
                IMongoCollection<ParentModel> colectionParent = _context.GetCollection<ParentModel>(i);
                _parentCollection.Add(i, colectionParent);
            }
        }

        public IMongoDatabase Database
        {
            get { return _context; }
        }

        public IMongoClient Client
        {
            get { return _mongoClient; }
        }

        public IMongoCollection<User> Users { get => _users; }

        // public IMongoCollection<Role> Roles { get => _roles; }

        public IMongoCollection<Menu> Menu { get => _menu; }

        public IMongoCollection<File> Files { get => _file; }

       // public IMongoCollection<File> FilesMinio { get => _fileMinio; }

        // public IMongoCollection<Module> Modules { get => _module; }

        public IMongoCollection<Logging> Loggings { get => _logging; }

        public IMongoCollection<RefreshToken> RefreshToken { get => _refreshToken; }

        public IMongoCollection<UnitRole> UnitRole { get => _unitRole; }

        public IMongoCollection<DonVi> DonVis { get => _donVi; }

        public IMongoCollection<SyncResultModel> SYNC_RESULT { get => _syncResult; }

        public IMongoCollection<DiaGioiHanhChinhModel> DiaGioiHanhChinh { get => _diaGioiHanhChinh; }

        public IMongoCollection<ErrorModel> ERROR { get => _error; }

        private Dictionary<string, IMongoCollection<CommonModel>> CommonCollection { get => _listCommonCollection; }

        public IMongoCollection<CommonModel> GetCategoryCollectionAs(string collectionName)
        {
           return  CommonCollection[collectionName];
        }

        private Dictionary<string, IMongoCollection<ParentModel>> ParentCollection { get => _parentCollection; }

        public IMongoCollection<File> FILES { get; internal set; }

        public IMongoCollection<ParentModel> GetParentCollectionAs(string collectionName)
        {
            return  ParentCollection[collectionName];
        }
    }
}
