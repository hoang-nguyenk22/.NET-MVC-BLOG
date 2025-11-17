using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace net_mvc.Services.AuthService;

public class JwtService(IConfiguration configuration)
{
    private readonly IConfiguration configuration = configuration;
    public string JWT_COOKIE_NAME { get => configuration["JWT:JWT_COOKIE_NAME"]
    ?? throw new InvalidOperationException("JWT COOKIE NAME NOT FOUND"); }
    private string JWT_SECRET => configuration["JWT:SECRET"]
    ?? throw new InvalidOperationException("JWT SECRET NOT FOUND");
    public List<string> _PATHS => [.. configuration.GetValue("_PATHS", "").Split(",")]; // empty list if null
    public string GenerateJwtToken(IEnumerable<Claim> claims)
    {
        var securityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(JWT_SECRET));
        var signingCredentials = new SigningCredentials(key: securityKey, SecurityAlgorithms.HmacSha256);
        var jwtSecurityToken = new JwtSecurityToken(
            issuer: configuration["JWT:ISSUER"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: signingCredentials
        );
        return new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
    }
    public JwtSecurityToken ValidateJwtSecurityToken(string jwtToken)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JWT_SECRET));
        new JwtSecurityTokenHandler().ValidateToken(jwtToken, new TokenValidationParameters
        {
            ValidIssuer = configuration["JWT:ISSUER"],
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
        },out SecurityToken token);
        return (JwtSecurityToken)token;
    }
}