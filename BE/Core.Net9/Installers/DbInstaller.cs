using Core.Net9.Data;
using Core.Net9.Interfaces;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Interfaces.Core;
using Core.Net9.Interfaces.NghiepVu;
using Core.Net9.Interfaces.SyncResult;
using Core.Net9.Services.BaseServices;
using Core.Net9.Services.CommonServices;
using Core.Net9.Services.Core;
using Core.Net9.Services.NghiepVuServices;

using DefaultRepository.Interfaces;

namespace Core.Net9.Installers
{
    public class DbInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<DataContext>();
          
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IMenuService, MenuService>();
            services.AddScoped<ILoggingService, LoggingService>();
            services.AddScoped<IRefreshTokenService, RefreshTokenService>();
            services.AddScoped<IDiaGioiHanhChinhService,DiaGioiHanhChinhService>();
            services.AddScoped<ICategoryService,CategoryService>();
            services.AddScoped<IUnitRoleService,UnitRoleService>();
            // Common 
            services.AddScoped<IDonViService, DonViService>();
            services.AddScoped<ICommonService, CommonService>();
            services.AddScoped<IFileMinioService, FileMinioService>();
           
        }
    }
}