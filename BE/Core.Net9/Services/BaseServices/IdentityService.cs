using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Net9.Authorization;
using Core.Net9.Constant;
using Core.Net9.Data;
using Core.Net9.Helpers;
using Core.Net9.Interfaces;
using Core.Net9.Interfaces.BaseInterfaces;
using Core.Net9.Models.BaseModels;
using DefaultRepository.Constant;
using DefaultRepository.Exceptions;
using DefaultRepository.Extensions;
using DefaultRepository.Helpers;
using DefaultRepository.Models.BaseModels;
using Microsoft.IdentityModel.Tokens;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using EResultResponse = DefaultRepository.Exceptions.EResultResponse;


namespace Core.Net9.Services.BaseServices
{
    public class IdentityService : BaseService, IIdentityService
    {
        private readonly IUserService _userService;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly JwtSettings _jwtSettings;
        private readonly TokenValidationParameters _tokenValidationParameters;
        private readonly ILoggingService _logger;
        private readonly IMenuService _menuService;
        private DataContext _context;

        public IdentityService(
            ILoggingService logger,
            DataContext context,
            IUserService userService,
            IRefreshTokenService refreshTokenService,
            JwtSettings jwtSettings,
            TokenValidationParameters tokenValidationParameters,
            IHttpContextAccessor httpContext,
            IMenuService menuService
        ) : base(context, httpContext)
        {
            _context = context;
            _userService = userService;
            _refreshTokenService = refreshTokenService;
            _jwtSettings = jwtSettings;
            _logger = logger;
            _menuService = menuService;
            _tokenValidationParameters = tokenValidationParameters;
        }

        public async Task<bool> CheckUser(string userName)
        {
            var existingUser = await _userService.FindUserWithUserName(userName);

            if (existingUser != default)
            {
                return true;
            }

            return false;
        }

        public async Task<AuthResponse> RegisterAsync(User userModel)
        {
            var createdUser = await _userService.Create(userModel);

            return await GenerateAuthenticationResultForUserAsync(createdUser);
        }

        public async Task<dynamic> LoginAsync(AuthRequest model)
        {
            var user = await Authenticate(model);

            if (!user.IsActived)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Tài khoản hiện tại đang bị khóa.");
            }
            else if (user.IsRequireVerify)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Tài khoản chưa được xác minh.");
            }
            await _logger.WithCollectionName(DefaultDbContext.USERS)
                .WithAction(EActionLog.LOGIN.ToString())
                .WithActionResult(EActionResultLog.SUCCESS.ToString())
                .WithContent( "Tài khoản " + model.UserName + " đã "+ DefaultMessage.LOGIN_SUCCESS)
                .SaveChanges();
            return await GenerateAuthenticationResultForUserAsync(user);
        }
        
        public async Task<AuthResponse> TokenAsync(AuthRequest model)
        {
            var usertemp = await _userService.FindUserWithUserName(model.UserName);
            if (usertemp == null)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Không tìm thấy người dùng.");
            }

            var temp = await _refreshTokenService.GetByUserId(usertemp.Id);
            if (temp != null && !String.IsNullOrEmpty(temp.Token))
            {
                var validatedToken = GetPrincipalFromToken(temp.Token);

                if (validatedToken != null)
                {
                    var expiryDateUnix =
                        long.Parse(validatedToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

                    var expiryDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                        .AddSeconds(expiryDateUnix);

                    if (expiryDateTimeUtc > DateTime.UtcNow)
                    {
                        var userLogin = new UserLogin(usertemp);
                        return new AuthResponse(
                            userLogin,
                            temp.Token,
                            temp.JwtId,
                            temp.ExpiryDate
                        );
                    }
                }
            }

            var user = await Authenticate(model);

            if (user == null)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Tài khoản hoặc mật khẩu không chính xác!");
            }

            return await GenerateAuthenticationResultForUserAsync(user);
        }

        public async Task<AuthResponse> RefreshTokenAsync(AuthRequest model)
        {
            var validatedToken = GetPrincipalFromToken(model.Token);

            if (validatedToken == null)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Invalid Token");
            }

            var expiryDateUnix =
                long.Parse(validatedToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

            var expiryDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                .AddSeconds(expiryDateUnix);

            if (expiryDateTimeUtc > DateTime.UtcNow)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This token hasn't expired yet");
            }

            var jti = validatedToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Jti).Value;

            var storedRefreshToken = await _refreshTokenService.GetByJwtId(model.RefreshToken);

            if (storedRefreshToken == null)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This refresh token does not exist");
            }

            if (DateTime.UtcNow > storedRefreshToken.ExpiryDate)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This refresh token has expired");
            }

            if (storedRefreshToken.Invalidated)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This refresh token has been invalidated");
            }

            if (storedRefreshToken.Used)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This refresh token has been used");
            }

            if (storedRefreshToken.JwtId != jti)
            {
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("This refresh token does not match this JWT");
            }

            storedRefreshToken.Used = true;
            await _refreshTokenService.Update(storedRefreshToken);

            var user = await _userService.GetById(validatedToken.Claims.Single(x => x.Type == "id").Value);
            var authtoken = await GenerateAuthenticationResultForUserAsync(user);
            storedRefreshToken.Token = authtoken.Token;
            await _refreshTokenService.Update(storedRefreshToken);
            return authtoken;
        }

        public async Task<User> Authenticate(AuthRequest model)
        {
            var docs = _context.Users.Aggregate()
                .Match(Builders<User>.Filter.Where(x=>!x.IsDeleted  && x.UserName == model.UserName ))
                .Lookup("UnitRole",
                    "UnitRoleId",
                    "_id",
                    "ListUnitRole")
                .As<BsonDocument>()
                .FirstOrDefault();
            if (docs == null)
            {
                await _logger.WithCollectionName(DefaultDbContext.USERS)
                     .WithAction(EActionLog.LOGIN.ToString())
                     .WithActionResult(EActionResultLog.FAIL.ToString())
                     .WithContent($"Không tìm thấy tài khoản ${model.UserName}")
                     .SaveChanges();
                 
                 throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Không tìm thấy tài khoản");
            }
            if (docs["ListUnitRole"] == null)
            {
                await _logger.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.LOGIN.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent($"Tài khoản {model.UserName} chưa được thiết lập quyền !")
                    .SaveChanges();
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage( $"Tài khoản {model.UserName} chưa được thiết lập quyền !");
            }
            var role= BsonSerializer.Deserialize<UnitRole>(docs["ListUnitRole"][0].ToBsonDocument());
            if (role == null || role.ListMenu.Count == 0 || role.ListMenu == default) 
            {
                await _logger.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.LOGIN.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent( $"Tài khoản {model.UserName} chưa được thiết lập menu !")
                    .SaveChanges();
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage($"Tài khoản {model.UserName} chưa được thiết lập menu !");
            }
            docs.ToBsonDocument().Remove("ListUnitRole");
            var user = BsonSerializer.Deserialize<User>(docs);
            if (!PasswordExtensions.VerifyPasswordHash(model.Password, user.PasswordHash, user.PasswordSalt))
            {
                await _logger.WithCollectionName(DefaultDbContext.USERS)
                    .WithAction(EActionLog.LOGIN.ToString())
                    .WithActionResult(EActionResultLog.FAIL.ToString())
                    .WithContent( $"Tài khoản {model.UserName} đã nhập sai tài khoản hoặc mật khẩu")
                    .SaveChanges();
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("MẬT KHẨU SAI. VUI LÒNG KIỂM TRA LẠI MẬT KHẨU !");
            }
            if (PasswordExtensions.VerifyPasswordHash(DefaultPassword.Password, user.PasswordHash, user.PasswordSalt))
            {
                user.IsRequireChangePassword = true;
            }
            user.UnitRoleView = new UnitRoleShort(role);
                if (role.ListMenu.Count > 0)
                {
                    List<Menu> listMenus = await _context.Menu
                        .Find(x => role.ListMenu.Contains(x.Resource) && !x.IsDeleted).ToListAsync();
                    if (listMenus.Count > 0)
                    {
                        var menu = await _menuService.GetTreeListMenuForCurrentUser(listMenus);
                        user.Menu = menu;
                    }
                }
                return user;
        }
        
        private async Task<dynamic> GenerateAuthenticationResultForUserAsync(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.UserName),
                new Claim("id", user.Id)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.Add(_jwtSettings.TokenLifetime),
                SigningCredentials =
                    new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var refreshToken = new RefreshToken
            {
                JwtId = token.Id,
                UserId = user.Id,
                Token = tokenHandler.WriteToken(token),
                CreationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.Add(_jwtSettings.TokenRefreshStore)
            };

            var createdRefreshToken = await _refreshTokenService.Create(refreshToken);

            var userLogin = new UserLogin(user);
            userLogin.Token = refreshToken.Token;
            userLogin.ExpiryDate = DateTime.UtcNow.Add(_jwtSettings.TokenLifetime).ToString(FormatTime.FORMAT_DATE);
    //        return CreatedAt.HasValue ? CreatedAt.Value.ToLocalTime().ToString(FormatTime.FORMAT_DATE) : ""; }
         
            // return new AuthResponse(userLogin,
            //     tokenHandler.WriteToken(token),
            //     refreshToken.JwtId,
            //     tokenDescriptor.Expires.HasValue ? tokenDescriptor.Expires.Value : refreshToken.ExpiryDate
            // );
            // var a =  new AuthResponse(userLogin);
            return userLogin;
        }

        private ClaimsPrincipal GetPrincipalFromToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                var principal = tokenHandler.ValidateToken(token, _tokenValidationParameters, out var validatedToken);
                if (!IsJwtWithValidSecurityAlgorithm(validatedToken))
                {
                    return null;
                }

                return principal;
            }
            catch
            {
                return null;
            }
        }

        private bool IsJwtWithValidSecurityAlgorithm(SecurityToken validatedToken)
        {
            return (validatedToken is JwtSecurityToken jwtSecurityToken) &&
                   jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256,
                       StringComparison.InvariantCultureIgnoreCase);
        }


        public async Task<AuthResponsePaygov> GetTokenOthers(AuthRequest model)
        {

            var usertemp = await _userService.FindUserWithUserName(model.UserName);
            if (usertemp == null)
            {
                // await _logger.WithAction(nameof(GetTokenOthers))
                //     .WithActionResult(EResultResponse.FAIL.ToString())
                //     .WithUserName(model.UserName ?? "")
                //     .WithContentLog($"Not found user with username: {model.UserName}").SaveChanges();
                
                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Không tìm thấy người dùng.");
            }

            var temp = await _refreshTokenService.GetByUserId(usertemp.Id);
            if (temp != null && !String.IsNullOrEmpty(temp.Token))
            {
                var validatedToken = GetPrincipalFromToken(temp.Token);

                if (validatedToken != null)
                {
                    var expiryDateUnix =
                        long.Parse(validatedToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

                    var expiryDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                        .AddSeconds(expiryDateUnix);

                    if (expiryDateTimeUtc > DateTime.UtcNow)
                    {
                        var userLogin = new UserLogin(usertemp);
                        return new AuthResponsePaygov(userLogin, temp.Token, temp.JwtId, temp.ExpiryDate)
                        {
                            expires_in = (int) (temp.ExpiryDate - DateTime.UtcNow).TotalSeconds
                        };
                    }
                }
            }
            var user = await Authenticate(model);

            return await GenerateAuthenticationResultForUserAsyncOrthers(user);
        }
        
        public async Task<AuthResponsePaygov> GetTokenPaygov(AuthRequest model)
        {

            var usertemp = await _userService.FindUserWithUserName(model.UserName);
            if (usertemp == null)
            {
                // await _logger.WithAction(nameof(GetTokenPaygov))
                //     .WithActionResult(EResultResponse.FAIL.ToString())
                //     .WithUserName(model.UserName ?? "")
                //     .WithContentLog($"Not found user with username: {model.UserName}").SaveChanges();

                throw new ResponseMessageException().WithCode(EResultResponse.FAIL.ToString())
                    .WithMessage("Không tìm thấy người dùng.");
            }

            var temp = await _refreshTokenService.GetByUserId(usertemp.Id);
            if (temp != null && !String.IsNullOrEmpty(temp.Token))
            {
                var validatedToken = GetPrincipalFromToken(temp.Token);

                if (validatedToken != null)
                {
                    var expiryDateUnix =
                        long.Parse(validatedToken.Claims.Single(x => x.Type == JwtRegisteredClaimNames.Exp).Value);

                    var expiryDateTimeUtc = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)
                        .AddSeconds(expiryDateUnix);

                    if (expiryDateTimeUtc > DateTime.UtcNow)
                    {
                        var userLogin = new UserLogin(usertemp);
                        return new AuthResponsePaygov(userLogin, temp.Token, temp.JwtId, temp.ExpiryDate)
                        {
                            expires_in = (int) (temp.ExpiryDate - DateTime.UtcNow).TotalSeconds
                        };
                    }
                }
            }
            var user = await Authenticate(model);

            return await GenerateAuthenticationResultForUserAsyncOrthers(user);
        }
         
        private async Task<AuthResponsePaygov> GenerateAuthenticationResultForUserAsyncOrthers(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);

            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Email, user.UserName),
                new Claim("id", user.Id)
            };

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = DateTime.UtcNow.Add(_jwtSettings.OthersTokenLife),
                SigningCredentials =
                    new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);

            var refreshToken = new RefreshToken
            {
                JwtId = token.Id,
                UserId = user.Id,
                Token = tokenHandler.WriteToken(token),
                CreationDate = DateTime.UtcNow,
                ExpiryDate = DateTime.UtcNow.Add(_jwtSettings.OthersTokenLife)
            };

            var createdRefreshToken = await _refreshTokenService.Create(refreshToken);
            // string strPageRole = _userManager.GetSringTotalPageRole(user);
            var userLogin = new UserLogin(user);
            return new AuthResponsePaygov(userLogin, tokenHandler.WriteToken(token), createdRefreshToken.JwtId,  tokenDescriptor.Expires.HasValue ? tokenDescriptor.Expires.Value : refreshToken.ExpiryDate)
            {
                expires_in = (int)_jwtSettings.PaygovTokenLife.TotalSeconds
            };
        }
    }
}