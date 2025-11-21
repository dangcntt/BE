using Core.Net9.Models.BaseModels;
using DefaultRepository.Models.BaseModels;
using DefaultRepository.NghiepVu;

namespace Core.Net9.Helpers
{
    public class AuthResponse
    {
        public UserLogin User { get; set; }

        public string Token { get; set; }

        public string RefreshToken { get; set; }

        public DateTime ExpiryDate { get; set; }

        public string UserId { get; set; }

        public string UserName { get; set; }

        public bool IsRequireVerify { get; set; }

        public bool IsRequireChangePassword { get; set; }
        
        public AuthResponse(UserLogin user, string token, string refreshToken, DateTime expiryDate)
        {
            Token = token;
            ExpiryDate = expiryDate.ToLocalTime();
            RefreshToken = refreshToken;
            User = user;
            UserId = user.Id;
            UserName = user.UserName;
            IsRequireVerify = user.IsRequireVerify;
            IsRequireChangePassword = user.IsRequireChangePassword;
        }

        public AuthResponse(UserLogin user)
        {
            User = user;
        }
    }

    public class UserLogin
    {
        public UserLogin() { }

        public UserLogin(User model)
        {
            Id = model.Id;
            UserName = model.UserName;
            FullName = model.FullName;
            Ability = (model.UnitRoleView != null && model.UnitRoleView.ListSubject != default) ? model.UnitRoleView.ListSubject : null ;
            Menu = model.Menu;
            Avatar = model.Avatar;
            IsRequireVerify = model.IsRequireVerify;
            IsRequireChangePassword = model.IsRequireChangePassword;
            DonVi = model.DonVi;
            Email = model.Email;

        }

        public string Id { get; set; }

        public string UserName { get; set; }

        public string FullName { get; set; }

        public string PhoneNumber { get; set; }

        public string Email { get; set; }


        // public List<string> Permissions { get; set; }

        public string Avatar { get; set; }

        public bool IsRequireVerify { get; set; }

        public bool IsRequireChangePassword { get; set; }

        public  dynamic Menu { get; set; }
        
        public DonViShort DonVi { get; set; }
        
        public  List<Subject> Ability { get; set; }

        public string Token { get; set; }
        
        public string ExpiryDate { get; set; }
    }
    
    public class TokenResult
    {
        public string access_token { get; set; }
        public string scope { get; set; } = "am_application_scope default";
        public string token_type { get; set; } = "Bearer";
        public int expires_in { get; set; }
    }
    public class TokenResultFail
    {
        public string error { get; set; } = "invalid_client";
        public string error_description { get; set; } = "A valid OAuth client could not be found.";
    }
    
    public class AuthResponsePaygov : AuthResponse
    {
        public int expires_in { get; set; }
        
        public AuthResponsePaygov(UserLogin user, string token, string refreshToken, DateTime expiryDate) : base(user, token, refreshToken, expiryDate)
        {
        }

        public AuthResponsePaygov(UserLogin user) : base(user)
        {
        }
    }
}