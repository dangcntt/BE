using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Core.Net9.Models.BaseModels;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace Core.Net9.Authorization;

public interface IJwtUtils
{
    string GenerateJwtToken(User user);
    string? ValidateJwtToken(string? token); // Trả về nullable string
}

public class JwtUtils : IJwtUtils
{
    private readonly JwtSettings _jwtSettings;
    private readonly byte[] _key; // Lưu key dưới dạng byte để tái sử dụng

    public JwtUtils(IOptions<JwtSettings> jwtSettings)
    {
        _jwtSettings = jwtSettings.Value;

        if (string.IsNullOrEmpty(_jwtSettings.Secret))
            throw new ArgumentNullException("JWT Secret không được để trống");

        // Tối ưu: Chỉ encode 1 lần khi khởi tạo service
        _key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);
    }

    public string GenerateJwtToken(User user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.UserName),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            // Lưu ý: "id" là custom claim. Nếu muốn chuẩn có thể dùng ClaimTypes.NameIdentifier
            new("id", user.Id)
        };

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.Add(_jwtSettings.TokenLifetime),
            // Sử dụng _key đã cache
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(_key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string? ValidateJwtToken(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var tokenHandler = new JwtSecurityTokenHandler();

        try
        {
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(_key), // Dùng _key cache
                ValidateIssuer = false,
                ValidateAudience = false,
                // ClockSkew: Thời gian lệch cho phép. Zero nghĩa là hết hạn là chặn ngay lập tức.
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            // Lấy claim an toàn hơn bằng toán tử ?.
            var userId = jwtToken.Claims.FirstOrDefault(x => x.Type == "id")?.Value;

            return userId;
        }
        catch
        {
            // Nếu token hết hạn, sai chữ ký, hoặc sai định dạng -> trả về null
            // Bạn có thể log lỗi ở đây nếu cần
            return null;
        }
    }
}