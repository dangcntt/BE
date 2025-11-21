using System.Text;
using Core.Net9.Authorization;
using Core.Net9.Interfaces.BaseInterfaces; // Đảm bảo namespace đúng
using Core.Net9.Services.BaseServices;    // Đảm bảo namespace đúng
using DefaultRepository.Extensions;
using DefaultRepository.Models.BaseModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;

namespace Core.Net9.Installers
{
    public class MvcInstaller : IInstaller
    {
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            // 1. Cấu hình JWT Settings
            var jwtSettings = new JwtSettings();
            configuration.Bind(nameof(JwtSettings), jwtSettings);
            services.AddSingleton(jwtSettings);

            // 2. Cấu hình AppApiKey
            var appApiKey = new AppApiKey();
            configuration.Bind(nameof(AppApiKey), appApiKey);
            services.AddSingleton(appApiKey);

            // 3. Đăng ký các Services cơ bản
            // Lưu ý: FileProvider ở đây có thể trùng lặp với logic trong Program.cs, 
            // nhưng nếu cần dùng Inject IFileProvider vào Controller thì giữ lại.
            services.AddSingleton<IFileProvider>(
                new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "Files")));

            services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
            services.AddSingleton<IJwtUtils, JwtUtils>();
            services.AddScoped<IIdentityService, IdentityService>();

            // 4. Cấu hình Authentication
            var key = Encoding.ASCII.GetBytes(jwtSettings.Secret);

            var tokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false, // Nên bật true nếu có domain cụ thể
                ValidateAudience = false, // Nên bật true nếu có domain cụ thể
                RequireExpirationTime = false,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero // Loại bỏ độ trễ mặc định 5 phút của token
            };

            // Đăng ký instance này để dùng lại ở nơi khác nếu cần (ví dụ: Refresh Token service)
            services.AddSingleton(tokenValidationParameters);

            services.AddAuthentication(x =>
            {
                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                x.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(x =>
            {
                x.SaveToken = true;
                x.RequireHttpsMetadata = false; // Dev: false, Prod: true
                x.TokenValidationParameters = tokenValidationParameters;

                x.Events = new JwtBearerEvents
                {
                    OnTokenValidated = async (context) =>
                    {
                        // Lấy Service từ Request Scope hiện tại
                        var userService = context.HttpContext.RequestServices.GetRequiredService<IUserService>();

                        // Giả sử extension method GetLoggedInUserId() lấy claim "id" từ token
                        var userId = context.Principal?.GetLoggedInUserId();

                        if (!string.IsNullOrEmpty(userId))
                        {
                            // TỐI ƯU: Nên cân nhắc dùng Caching ở đây thay vì gọi DB trực tiếp
                            var user = await userService.GetById(userId);

                            if (user == null)
                            {
                                // User không còn trong DB hoặc bị khóa -> Từ chối Token
                                context.Fail("Unauthorized: User not found or deleted.");
                            }
                            else
                            {
                                // Lưu thông tin user vào HttpContext để dùng ở Controller sau này
                                context.HttpContext.Items["User"] = user;
                            }
                        }
                        else
                        {
                            context.Fail("Unauthorized: Invalid Token Claims.");
                        }
                    }
                };
            });

            // NET 9: Dùng AddControllers thay vì AddMvc nếu chỉ làm API
            // AddNewtonsoftJson đã được cấu hình ở Program.cs nên không cần lặp lại ở đây
            services.AddControllers();
        }
    }
}